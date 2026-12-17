#!/usr/bin/env python3
"""BTC paper-trading and alert bot. PAPER ONLY: it never places orders.

Each run:
  1. Downloads public BTC-USD candles from Coinbase (no account, no API key).
  2. Replays every CLOSED 5-minute candle since the last run, in order, so a
     late or skipped run never skips a signal.
  3. Updates EMA 9 / session VWAP, flags crosses, and runs the paper books
     with the same fill rules as the backtest.
  4. Updates the daily trend rule (Donchian 20/10 plus the 8-rule count).
  5. Saves state.json, appends to trades.csv, rewrites STATUS.md, and sends
     phone alerts through ntfy if NTFY_TOPIC is set.

Usage:
  python3 bot.py                     run once (GitHub Actions does this every 5 min)
  python3 bot.py --loop              run every 60 s on your own computer
  python3 bot.py --start 2026-12-01  first run only: paper trade from that date
"""
import argparse
import csv
import datetime as dt
import json
import math
import os
import sys
import time
import urllib.parse
import urllib.request

HERE = os.path.dirname(os.path.abspath(__file__))
STATE = os.path.join(HERE, "state.json")
TRADES = os.path.join(HERE, "trades.csv")
STATUS = os.path.join(HERE, "STATUS.md")
CONFIG = os.path.join(HERE, "config.json")

API = "https://api.exchange.coinbase.com/products/{}/candles"
BAR = 300                      # 5 minutes in seconds
DAY = 86400
PT_USD = 0.01                  # 1 contract = 0.01 BTC, so 1 point = $0.01
UTC = dt.timezone.utc
try:
    from zoneinfo import ZoneInfo
    CT = ZoneInfo("America/Chicago")
    NYZ = ZoneInfo("America/New_York")
except Exception:              # no tz database: show UTC
    CT = NYZ = UTC

TRADE_FIELDS = ["book", "side", "entry_time_ct", "exit_time_ct", "entry",
                "exit_avg", "contracts", "gross_pts", "fees", "pnl", "reason"]


# ------------------------------------------------------------------ helpers
def ct(ts):
    return dt.datetime.fromtimestamp(ts, CT).strftime("%b %d %I:%M %p CT")


def day_of(ts):
    return dt.datetime.fromtimestamp(ts, UTC).strftime("%Y-%m-%d")


def money(x):
    return f"{'-' if x < 0 else '+'}${abs(x):,.2f}"


def load_json(path, default):
    if os.path.exists(path):
        with open(path) as f:
            return json.load(f)
    return default


def save_json(path, obj):
    tmp = path + ".tmp"
    with open(tmp, "w") as f:
        json.dump(obj, f, indent=1)
    os.replace(tmp, path)


# ------------------------------------------------------------------ data
def fetch(product, gran, start, end):
    """Coinbase public candles -> list of dicts, oldest first. Max 300 per call."""
    out, t = {}, start
    while t < end:
        t2 = min(end, t + gran * 300)
        q = urllib.parse.urlencode({
            "granularity": gran,
            "start": dt.datetime.fromtimestamp(t, UTC).isoformat(),
            "end": dt.datetime.fromtimestamp(t2, UTC).isoformat()})
        req = urllib.request.Request(API.format(product) + "?" + q,
                                     headers={"User-Agent": "btc-paper-bot"})
        for attempt in range(4):
            try:
                with urllib.request.urlopen(req, timeout=20) as r:
                    rows = json.load(r)
                break
            except Exception:
                if attempt == 3:
                    raise
                time.sleep(2 * (attempt + 1))
        for tt, lo, hi, op, cl, vol in rows:
            out[int(tt)] = dict(t=int(tt), o=float(op), h=float(hi), l=float(lo),
                                c=float(cl), v=float(vol))
        t = t2
        time.sleep(0.4)          # stay well under the public rate limit
    return [out[k] for k in sorted(out)]


# ------------------------------------------------------------------ indicators
def new_ind():
    return dict(ema=None, session=None, pv=0.0, vv=0.0, vwap=None,
                prev_state=0, prev_session=None, prev_c=None, trs=[], atr=None)


def update_ind(ind, bar, ema_len, src):
    """Same math as the backtest: EMA on close, session VWAP reset 00:00 UTC.
    Returns +1 / -1 on a cross inside the session, else 0."""
    sess = day_of(bar["t"])
    if sess != ind["session"]:
        ind.update(session=sess, pv=0.0, vv=0.0)
    if src == "hlc3":
        price = (bar["h"] + bar["l"] + bar["c"]) / 3
    else:
        price = (bar["o"] + bar["h"] + bar["l"] + bar["c"]) / 4
    ind["pv"] += price * bar["v"]
    ind["vv"] += bar["v"]
    if ind["vv"] > 0:
        ind["vwap"] = ind["pv"] / ind["vv"]
    a = 2.0 / (ema_len + 1)
    ind["ema"] = bar["c"] if ind["ema"] is None else ind["ema"] + a * (bar["c"] - ind["ema"])
    d = ind["ema"] - ind["vwap"]
    state = (d > 0) - (d < 0)
    cross = 0
    if ind["prev_session"] == sess and state != ind["prev_state"] and state != 0:
        cross = state
    ind["prev_state"], ind["prev_session"] = state, sess
    # ATR(14) on 5-min candles, for the vision book's stop
    pc = ind.get("prev_c")
    if pc is not None:
        tr = max(bar["h"] - bar["l"], abs(bar["h"] - pc), abs(bar["l"] - pc))
        trs = ind.setdefault("trs", [])
        trs.append(tr)
        del trs[:-14]
        ind["atr"] = sum(trs) / 14 if len(trs) == 14 else None
    ind["prev_c"] = bar["c"]
    return cross


# ------------------------------------------------------------------ daily trend
def trend_rules(daily):
    """daily: completed UTC daily candles, oldest first. Returns dict of rule -> 1/0."""
    c = [d["c"] for d in daily]
    n = len(c)
    out = {}

    def sma(k):
        return sum(c[-k:]) / k if n >= k else None

    for k in (50, 100, 200):
        m = sma(k)
        out[f"SMA{k}"] = int(m is not None and c[-1] > m)
    for k in (30, 60):
        out[f"MOM{k}"] = int(n > k and c[-1] > c[-1 - k])

    def donchian(nh, nl):
        pos = 0
        for i in range(max(nh, nl), n):
            hi = max(d["h"] for d in daily[i - nh:i])
            lo = min(d["l"] for d in daily[i - nl:i])
            if pos == 0 and c[i] > hi:
                pos = 1
            elif pos == 1 and c[i] < lo:
                pos = 0
        return pos

    out["Donchian20/10"] = donchian(20, 10)
    out["Donchian55/20"] = donchian(55, 20)

    def ema(span):
        a, e = 2 / (span + 1), None
        for x in c:
            e = x if e is None else e + a * (x - e)
        return e

    out["EMA20/50"] = int(n >= 50 and ema(20) > ema(50))
    return out


def donchian_short(daily, nl=20, nh=10):
    """Down-trend state: on after a close below the 20-day low, off after a close above the 10-day high."""
    pos = 0
    for i in range(max(nl, nh), len(daily)):
        lo = min(d["l"] for d in daily[i - nl:i])
        hi = max(d["h"] for d in daily[i - nh:i])
        c = daily[i]["c"]
        if pos == 0 and c < lo:
            pos = 1
        elif pos == 1 and c > hi:
            pos = 0
    return pos


# ------------------------------------------------------------------ paper books
def new_book(cfg):
    return dict(cfg=cfg, pos=0, qty=0, entry=0.0, entry_t=0, legs=[], stp=None,
                tgt=None, tgt_done=False, exit_next=False, enter_next=0,
                day=None, day_pnl=0.0,
                stats=dict(trades=0, wins=0, net=0.0, fees=0.0, gross=0.0,
                           peak=0.0, max_dd=0.0, streak=0, longest_losing=0,
                           best=None))


class Run:
    """Holds what happens during one run: alerts, new trades."""

    def __init__(self, alert_after):
        self.alert_after = alert_after
        self.alerts, self.trades = [], []

    def say(self, ts, msg):
        print(f"[{ct(ts)}] {msg}")
        if ts >= self.alert_after:
            self.alerts.append(msg)


def close_trade(b, name, px, ts, reason, run):
    if b["legs"]:
        reason = "half at target, rest " + reason
    b["legs"].append([b["qty"], px])
    pos, entry, fee = b["pos"], b["entry"], b["cfg"]["fee"]
    n = sum(q for q, _ in b["legs"])
    gpts = sum(q * (x - entry) * pos for q, x in b["legs"])
    fees = fee * n * 2
    pnl = gpts * PT_USD - fees
    exit_avg = sum(q * x for q, x in b["legs"]) / n
    run.trades.append(dict(book=name, side="LONG" if pos > 0 else "SHORT",
                           entry_time_ct=ct(b["entry_t"]), exit_time_ct=ct(ts),
                           entry=round(entry, 2), exit_avg=round(exit_avg, 2),
                           contracts=n, gross_pts=round(gpts / n, 1),
                           fees=round(fees, 2), pnl=round(pnl, 2), reason=reason))
    s = b["stats"]
    s["trades"] += 1
    s["wins"] += pnl > 0
    s["net"] += pnl
    s["fees"] += fees
    s["gross"] += pnl + fees
    s["peak"] = max(s["peak"], s["net"])
    s["max_dd"] = min(s["max_dd"], s["net"] - s["peak"])
    s["streak"] = s["streak"] + 1 if pnl <= 0 else 0
    s["longest_losing"] = max(s["longest_losing"], s["streak"])
    s["best"] = pnl if s["best"] is None else max(s["best"], pnl)
    b.update(pos=0, qty=0, legs=[])
    run.say(ts, f"PAPER {name}: closed {'long' if pos > 0 else 'short'} {n} @ "
                f"{exit_avg:,.0f} ({reason}) {money(pnl)} after ${fees:.2f} fees. "
                f"Book total {money(s['net'])}")
    return pnl


def step_cross_book(b, name, bar, cross, trend, run):
    """One 5-min bar for an EMA/VWAP book. Same order as the backtest:
    fills at the open, then stop/target inside the bar, then decisions at the close."""
    cfg = b["cfg"]
    t, o, h, l, c = bar["t"], bar["o"], bar["h"], bar["l"], bar["c"]
    sess = day_of(t)
    if sess != b["day"]:
        b["day"], b["day_pnl"] = sess, 0.0
    slip = cfg["slippage_pts"]
    # 1) orders decided at the previous close fill at this open
    if b["exit_next"] and b["pos"]:
        b["day_pnl"] += close_trade(b, name, o - slip * b["pos"], t, "opposite cross", run)
    lim = cfg.get("daily_loss_limit")
    if b["enter_next"] and b["pos"] == 0:
        if lim is None or b["day_pnl"] > -lim:
            s = b["enter_next"]
            entry = o + slip * s
            b.update(pos=s, qty=cfg["contracts"], entry=entry, entry_t=t, legs=[],
                     tgt_done=False)
            st, tg = cfg.get("stop_pts"), cfg.get("target_pts")
            b["stp"] = entry - st * s if st else None
            b["tgt"] = entry + tg * s if (tg and cfg["target_fraction"] > 0) else None
            run.say(t, f"PAPER {name}: {'BUY' if s > 0 else 'SELL SHORT'} "
                       f"{cfg['contracts']} @ {entry:,.0f}"
                       + (f", stop {b['stp']:,.0f}" if b["stp"] else "")
                       + (f", target {b['tgt']:,.0f}" if b["tgt"] else ""))
        else:
            run.say(t, f"PAPER {name}: skipped entry, daily loss limit hit "
                       f"({money(b['day_pnl'])})")
    b["exit_next"], b["enter_next"] = False, 0
    pos = b["pos"]
    # 2) stop / target inside the bar (stop assumed first if both are touched)
    if pos:
        hit_stop = b["stp"] is not None and (l <= b["stp"] if pos > 0 else h >= b["stp"])
        hit_tgt = (b["tgt"] is not None and not b["tgt_done"] and
                   (h >= b["tgt"] if pos > 0 else l <= b["tgt"]))
        if hit_stop:
            b["day_pnl"] += close_trade(b, name, b["stp"] - slip * pos, t, "stop", run)
        elif hit_tgt:
            part = int(round(cfg["contracts"] * cfg["target_fraction"]))
            if part >= b["qty"]:
                b["day_pnl"] += close_trade(b, name, b["tgt"], t, "target", run)
            else:
                b["legs"].append([part, b["tgt"]])
                b["qty"] -= part
                b["tgt_done"] = True
                run.say(t, f"PAPER {name}: took {part} off at target {b['tgt']:,.0f}")
    pos = b["pos"]
    # 3) decisions at this close
    if cross:
        if pos and pos != cross:
            b["exit_next"] = True
        allowed = True
        if cfg.get("filter") == "daily_trend":
            allowed = (cross > 0) == bool(trend)
        if allowed and (pos != cross or b["exit_next"]):
            b["enter_next"] = cross


def step_vision_book(b, name, bar, cross, ind, trend_up, trend_dn, run):
    """The rules in the NinjaTrader indicator (VisionVwapEma), on BTC:
    cross in the daily-trend direction, 9:45 AM-3:30 PM New York, stop 1 x ATR(14),
    no target, exit at the next open after a close back across VWAP / an opposite
    cross / 3:55 PM NY. Max 3 trades and -2R per NY day. Size = $ risk / stop."""
    cfg = b["cfg"]
    t, o, h, l, c = bar["t"], bar["o"], bar["h"], bar["l"], bar["c"]
    ny = dt.datetime.fromtimestamp(t, NYZ)          # bar START time in New York
    hhmm = ny.hour * 100 + ny.minute
    weekday = ny.weekday() < 5
    entry_ok = weekday and cfg["entry_start_hhmm"] <= hhmm <= cfg["entry_end_hhmm"]
    flat_now = (not weekday) or hhmm >= cfg["flat_hhmm"] or hhmm < 930
    nyday = ny.strftime("%Y-%m-%d")
    if nyday != b["day"]:
        b.update(day=nyday, day_pnl=0.0, day_r=0.0, day_trades=0)
    slip = cfg["slippage_pts"]

    def close(px, why):
        r = (px - b["entry"]) * b["pos"] / b["dist"]
        b["day_r"] = b.get("day_r", 0.0) + r
        b["r_total"] = b.get("r_total", 0.0) + r
        close_trade(b, name, px, t, f"{why}, {r:+.1f}R before fees", run)

    # 1) orders decided at the previous close fill at this open
    if b["exit_next"] and b["pos"]:
        close(o - slip * b["pos"], b.get("exit_why", "exit"))
    b["exit_next"] = False
    if b["enter_next"] and b["pos"] == 0:
        s = b["enter_next"]
        entry = o + slip * s
        dist = b["pend_dist"]
        qty = max(1, min(cfg["max_contracts"], int(cfg["risk_usd"] // (dist * PT_USD))))
        b.update(pos=s, qty=qty, entry=entry, entry_t=t, legs=[], dist=dist,
                 stp=entry - dist * s, tgt=None, tgt_done=False)
        b["day_trades"] = b.get("day_trades", 0) + 1
        run.say(t, f"PAPER {name}: {'BUY' if s > 0 else 'SELL SHORT'} {qty} @ {entry:,.0f}, "
                   f"stop {b['stp']:,.0f} ({dist:,.0f} pts = 1 ATR), no target")
    b["enter_next"] = 0
    pos = b["pos"]
    # 2) stop inside the bar
    if pos and (l <= b["stp"] if pos > 0 else h >= b["stp"]):
        close(b["stp"] - slip * pos, "stop")
    pos = b["pos"]
    # 3) decisions at this close
    if pos:
        why = None
        if flat_now:
            why = "end of NY day"
        elif (pos > 0 and c < ind["vwap"]) or (pos < 0 and c > ind["vwap"]):
            why = "closed back across VWAP"
        elif cross == -pos:
            why = "opposite cross"
        if why:
            b["exit_next"], b["exit_why"] = True, why
    atr = ind.get("atr")
    if cross and pos == 0 and entry_ok and not flat_now and atr:
        trend_ok = trend_up if cross > 0 else (trend_dn and cfg.get("allow_shorts", True))
        if (trend_ok and b.get("day_trades", 0) < cfg["max_trades_per_day"]
                and b.get("day_r", 0.0) > -cfg["daily_loss_r"]):
            b["enter_next"], b["pend_dist"] = cross, cfg["stop_atr"] * atr


def step_trend_book(b, name, bar, trend, run):
    """Daily trend book: long when the rule is long, cash otherwise.
    The rule is read at the UTC day close; this fills at the next 5-min open."""
    cfg = b["cfg"]
    t, o = bar["t"], bar["o"]
    want = int(trend)
    if want == (b["pos"] > 0):
        return
    slip = cfg["slippage_pts"]
    if b["pos"] and not want:
        close_trade(b, name, o - slip, t, "daily trend turned off", run)
    elif want and not b["pos"]:
        entry = o + slip
        n = max(1, int(cfg["notional_usd"] // (entry * PT_USD)))
        b.update(pos=1, qty=n, entry=entry, entry_t=t, legs=[], stp=None, tgt=None)
        run.say(t, f"PAPER {name}: BUY {n} @ {entry:,.0f} (daily trend turned on)")


# ------------------------------------------------------------------ status page
def write_status(st, cfg, last_bar, price, rules, now):
    lines = ["# BTC paper bot: status", "",
             f"Updated {ct(now)}. Last closed 5-min candle {ct(last_bar['t'])}, "
             f"BTC {price:,.0f}. **Paper only: no real orders.**", ""]
    ind = st["ind"]
    side = "above" if ind["ema"] > ind["vwap"] else "below"
    lines += [f"**5-min:** EMA 9 {ind['ema']:,.0f} is {side} VWAP {ind['vwap']:,.0f}.", ""]
    on = sum(rules.values())
    d = rules.get("Donchian20/10", 0)
    lines += [f"**Daily trend rule (Donchian 20/10):** {'LONG' if d else 'CASH'}. "
              f"Trend rules long: {on} of {len(rules)} "
              f"({', '.join(k for k, v in rules.items() if v) or 'none'}).", ""]
    lines += ["| Book | Position | Trades | Win rate | Net after fees | Fees paid | "
              "Gross before fees | Max drawdown | Longest losing streak |",
              "|---|---|---|---|---|---|---|---|---|"]
    for name, b in st["books"].items():
        s = b["stats"]
        if b["pos"]:
            open_pnl = (price - b["entry"]) * b["pos"] * b["qty"] * PT_USD
            posn = (f"{'LONG' if b['pos'] > 0 else 'SHORT'} {b['qty']} @ "
                    f"{b['entry']:,.0f} ({money(open_pnl)} open)")
        else:
            posn = "flat"
        wr = f"{100 * s['wins'] / s['trades']:.0f}%" if s["trades"] else "-"
        lines.append(f"| {name} | {posn} | {s['trades']} | {wr} | {money(s['net'])} | "
                     f"${s['fees']:,.2f} | {money(s['gross'])} | {money(s['max_dd'])} | "
                     f"{s['longest_losing']} |")
    lines += ["", f"Paper trading since {st['started_ct']}.", "",
              "## Book rules"]
    for name, b in st["books"].items():
        lines.append(f"- **{name}**: {b['cfg']['describe']}")
    lines += ["", "## Last 15 paper trades", ""]
    rows = []
    if os.path.exists(TRADES):
        with open(TRADES) as f:
            rows = list(csv.DictReader(f))[-15:]
    if rows:
        lines += ["| Book | Side | In | Out | Entry | Exit | Qty | P&L | Why |",
                  "|---|---|---|---|---|---|---|---|---|"]
        for r in reversed(rows):
            lines.append(f"| {r['book']} | {r['side']} | {r['entry_time_ct']} | "
                         f"{r['exit_time_ct']} | {float(r['entry']):,.0f} | "
                         f"{float(r['exit_avg']):,.0f} | {r['contracts']} | "
                         f"{money(float(r['pnl']))} | {r['reason']} |")
    else:
        lines.append("None yet.")
    lines += ["", "## Read this before trusting any number here",
              "- A few weeks of paper results is a small sample. In the 1-year "
              "backtest, one good week (Dec 12-16) looked great and the year lost.",
              "- Compare *your_rule* with *trend_filtered*. If neither beats zero "
              "after fees over 100+ trades, the setup has no edge.", ""]
    with open(STATUS, "w") as f:
        f.write("\n".join(lines))


# ------------------------------------------------------------------ alerts
def notify(alerts):
    topic = os.environ.get("NTFY_TOPIC", "").strip()
    if not alerts or not topic:
        return
    body = "\n".join(alerts[-12:])
    if len(alerts) > 12:
        body = f"({len(alerts) - 12} older alerts in the log)\n" + body
    req = urllib.request.Request(
        f"https://ntfy.sh/{urllib.parse.quote(topic)}", data=body.encode(),
        headers={"Title": "BTC paper bot", "User-Agent": "btc-paper-bot"})
    try:
        urllib.request.urlopen(req, timeout=15).read()
    except Exception as e:                       # an alert failure never stops the bot
        print("ntfy failed:", e)


# ------------------------------------------------------------------ main loop
def process(st, cfg, bars, daily, run):
    """Feed closed 5-min bars, oldest first. daily = completed daily candles."""
    product_ind = st["ind"]
    for bar in bars:
        if bar["t"] <= st["last_bar"]:
            continue
        sess = day_of(bar["t"])
        trading = bar["t"] >= st["trade_from"]
        # daily rules use days that closed before this bar's day
        if sess != st.get("trend_day"):
            hist = [d for d in daily if day_of(d["t"]) < sess]
            if len(hist) >= 60:
                rules = trend_rules(hist)
                d = rules["Donchian20/10"]
                if st.get("trend") is not None and d != st["trend"] and trading:
                    run.say(bar["t"], f"DAILY TREND RULE changed: now {'LONG' if d else 'CASH'} "
                                      f"(BTC {hist[-1]['c']:,.0f}, {sum(rules.values())}/8 trend rules long)")
                st["trend"], st["rules"], st["trend_day"] = d, rules, sess
                st["trend_dn"] = donchian_short(hist)
        cross = update_ind(product_ind, bar, cfg["ema_length"], cfg["vwap_source"])
        if not trading:
            st["last_bar"] = bar["t"]
            continue
        heads_up(st, cfg, bar, cross, product_ind, run)
        if cross and cfg.get("alert_on_cross", True):
            run.say(bar["t"], f"5-min close {bar['c']:,.0f}: EMA 9 crossed "
                              f"{'ABOVE' if cross > 0 else 'BELOW'} VWAP "
                              f"{product_ind['vwap']:,.0f}")
        for name, b in st["books"].items():
            if b["cfg"]["type"] == "trend":
                if st.get("trend") is not None:
                    step_trend_book(b, name, bar, st["trend"], run)
            elif b["cfg"]["type"] == "vision":
                step_vision_book(b, name, bar, cross, product_ind, st.get("trend", 0),
                                 st.get("trend_dn", 0), run)
            else:
                step_cross_book(b, name, bar, cross, st.get("trend", 0), run)
        st["last_bar"] = bar["t"]


def heads_up(st, cfg, bar, cross, ind, run):
    """GET READY alert for the vision book: EMA is closing in on VWAP from the side that
    would give a signal the daily trend allows, inside (or 15 min before) NY entry hours.
    Same logic as the NinjaTrader indicator. Fires once per setup."""
    vb = next(((n, b) for n, b in st["books"].items() if b["cfg"]["type"] == "vision"), None)
    gap = ind["ema"] - ind["vwap"]
    prev = ind.get("gap_prev")
    ind["gap_prev"] = gap
    if cross:
        st["headsup"] = 0
    atr = ind.get("atr")
    if vb is None or prev is None or not atr:
        return
    name, b = vb
    c = b["cfg"]
    k = c.get("heads_up_atr", 0.3)
    if abs(gap) > 2 * k * atr:
        st["headsup"] = 0
    if k <= 0 or b["pos"] or b["enter_next"] or b["exit_next"]:
        return
    ny = dt.datetime.fromtimestamp(bar["t"], NYZ)
    m = ny.hour * 60 + ny.minute
    start = c["entry_start_hhmm"] // 100 * 60 + c["entry_start_hhmm"] % 100
    end = c["entry_end_hhmm"] // 100 * 60 + c["entry_end_hhmm"] % 100
    if ny.weekday() >= 5 or not (start - 15 <= m <= end):
        return
    want = 1 if gap < 0 else -1
    allowed = st.get("trend", 0) if want > 0 else (st.get("trend_dn", 0) and c.get("allow_shorts", True))
    same_day = b.get("day") == ny.strftime("%Y-%m-%d")
    limits_ok = not same_day or (b.get("day_trades", 0) < c["max_trades_per_day"]
                                 and b.get("day_r", 0.0) > -c["daily_loss_r"])
    if allowed and limits_ok and abs(gap) <= k * atr and abs(gap) < abs(prev) and st.get("headsup", 0) != want:
        st["headsup"] = want
        what = "BUY" if want > 0 else "SHORT"
        run.say(bar["t"], f"GET READY (paper, {name} rules): BTC may give a {what} signal in the next "
                          f"few candles. EMA 9 {ind['ema']:,.0f} is closing in on VWAP {ind['vwap']:,.0f}.")


def daily_checkin(st, cfg, bars, now, run):
    """Once a day, after the check-in hour (Central time), send a short 'still alive' summary,
    so a quiet day without signals never looks like a broken bot."""
    if not bars or st.get("ind", {}).get("ema") is None:
        return
    hour = cfg.get("checkin_hour_ct", 8)
    local = dt.datetime.fromtimestamp(now, CT)
    today = local.strftime("%Y-%m-%d")
    if local.hour < hour or st.get("checkin_day") == today:
        return
    st["checkin_day"] = today
    ind = st["ind"]
    price = bars[-1]["c"]
    side = "ABOVE" if ind["ema"] > ind["vwap"] else "BELOW"
    trend = ("UP (vision: buys only)" if st.get("trend") else
             "DOWN (vision: shorts only)" if st.get("trend_dn") else "NONE (vision: no trades)")
    lines = [f"Good morning. Bot is running. BTC {price:,.0f}.",
             f"EMA 9 is {side} VWAP. Daily trend: {trend}."]
    for name, b in st["books"].items():
        p = ("flat" if not b["pos"] else
             f"{'LONG' if b['pos'] > 0 else 'SHORT'} from {b['entry']:,.0f}")
        lines.append(f"{name}: {p}, total {money(b['stats']['net'])} ({b['stats']['trades']} trades)")
    run.alerts.append("\n".join(lines))
    print("Daily check-in queued.")


def init_state(cfg, start_ts, now):
    books = {name: new_book(bc) for name, bc in cfg["books"].items()}
    # warm up indicators on the 4 hours before the start, from the session start
    sess_start = start_ts - start_ts % DAY
    return dict(version=1, ind=new_ind(), books=books, last_bar=0,
                warm_from=min(sess_start, start_ts - 4 * 3600),
                trade_from=start_ts, started_ct=ct(start_ts), trend=None)


def once(cfg, start=None):
    now = int(time.time())
    st = load_json(STATE, None)
    if st is None:
        start_ts = now - now % BAR
        if start:
            start_ts = int(dt.datetime.strptime(start, "%Y-%m-%d").replace(tzinfo=UTC).timestamp())
        st = init_state(cfg, start_ts, now)
        print(f"New paper account. Trading from {ct(st['trade_from'])}.")
    else:
        for name, bc in cfg["books"].items():    # pick up config changes / new books
            st["books"].setdefault(name, new_book(bc))["cfg"] = bc
    from_ts = max(st["last_bar"] + BAR, st.get("warm_from", 0)) if st["last_bar"] else st["warm_from"]
    last_closed = now - now % BAR - BAR          # start time of the newest closed candle
    if now - (last_closed + BAR) < 20:           # give Coinbase 20 s to finalize it
        last_closed -= BAR
    bars = fetch(cfg["product"], BAR, from_ts, last_closed + BAR)
    bars = [b for b in bars if b["t"] <= last_closed]
    daily = fetch(cfg["product"], DAY, now - now % DAY - 299 * DAY, now - now % DAY)
    daily = [d for d in daily if d["t"] + DAY <= now]
    run = Run(alert_after=now - cfg.get("alert_window_minutes", 60) * 60)
    process(st, cfg, bars, daily, run)
    daily_checkin(st, cfg, bars, now, run)
    if run.trades:
        new = not os.path.exists(TRADES)
        with open(TRADES, "a", newline="") as f:
            w = csv.DictWriter(f, fieldnames=TRADE_FIELDS)
            if new:
                w.writeheader()
            w.writerows(run.trades)
    save_json(STATE, st)
    if bars:
        write_status(st, cfg, bars[-1], bars[-1]["c"], st.get("rules") or {}, now)
    notify(run.alerts)
    print(f"Processed {len(bars)} candles, {len(run.trades)} paper trades closed, "
          f"{len(run.alerts)} alerts.")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--loop", action="store_true", help="run every 60 seconds")
    ap.add_argument("--minutes", type=float, default=0,
                    help="keep checking every minute for this many minutes, then stop (used on GitHub)")
    ap.add_argument("--start", help="first run only: paper trade from this UTC date")
    ap.add_argument("--test-alert", action="store_true", help="send one test alert to your phone and stop")
    a = ap.parse_args()
    if a.test_alert:
        if not os.environ.get("NTFY_TOPIC", "").strip():
            sys.exit("NTFY_TOPIC is not set: add it under Settings > Secrets and variables > Actions.")
        notify(["TEST: your BTC paper bot can reach your phone. Real alerts come on EMA/VWAP crosses, "
                "paper trades, GET READY setups and daily trend changes."])
        print("Test alert sent.")
        return
    cfg = load_json(CONFIG, None)
    if cfg is None:
        sys.exit("config.json missing")
    stop_at = time.time() + a.minutes * 60 if a.minutes else None
    repeat = a.loop or stop_at is not None
    first = True
    while True:
        try:
            once(cfg, a.start if first else None)
        except Exception as e:
            if not repeat:
                raise
            print("run failed, retrying next minute:", e)
        first = False
        if not repeat:
            break
        wait = 60 - time.time() % 60 + 25              # 25 s after each minute
        if stop_at is not None and time.time() + wait > stop_at:
            break
        time.sleep(wait)


if __name__ == "__main__":
    main()
