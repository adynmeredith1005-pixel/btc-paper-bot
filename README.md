# BTC paper bot (24/7) + NinjaTrader alert bot

**Live scoreboard → [STATUS.md](STATUS.md)** (updates every 5 minutes) · **Every paper trade → [trades.csv](trades.csv)**

**NinjaTrader alert bot** (GET READY / BUY NOW / SHORT NOW / EXIT NOW for MES, MNQ, MYM, M2K, MGC, MCL) → **[ninjatrader/](ninjatrader/)**. Start with [ninjatrader/README.md](ninjatrader/README.md).

---

**Paper trading only.** It never logs in anywhere and never places orders. It reads public Bitcoin prices from Coinbase (no account or key needed) every 5 minutes and keeps four paper accounts ("books"):

| Book | Rules |
|---|---|
| **your_rule** | Your original EMA 9 / VWAP cross: 6 contracts, stop 300, half off at +600 |
| **trend_filtered** | Same, but only in the daily trend's direction |
| **vision** | The same rules as the NinjaTrader indicator VisionVwapEma (trend + NY hours + 1 ATR stop + VWAP exit) |
| **daily_trend** | The slow daily trend rule (Donchian 20/10), $15,000 at 1x |

Everything uses Coinbase nano fees ($0.563 per contract per side) and 5 points of slippage.

## Where to look
- **STATUS.md**: the live scoreboard, with each book's position, trades, win rate, net and gross P&L, drawdown, the daily trend, and the last 15 trades.
- **trades.csv**: every paper trade.
- **Actions tab → paper-bot → a run → "Run paper bot"**: the log of every signal.

## Phone alerts (optional, free, about 2 minutes)
1. Install the **ntfy** app (iPhone or Android).
2. Tap **+**. Subscribe to a topic name nobody would guess, e.g. `vision-btc-8h3k29x`. Anyone who knows the name can read the alerts.
3. In this repo, go to **Settings → Secrets and variables → Actions → New repository secret**. Name it `NTFY_TOPIC` and paste the topic name as the value.

**Test it:** Actions → paper-bot → **Run workflow** → type `yes` under "Only send a test alert" → **Run workflow**. Your phone should buzz within a minute.

Alerts: every EMA/VWAP cross, every paper entry and exit with P&L, and daily trend changes. Runs that start late send only the last 60 minutes of alerts.

## Start / stop
- **Starts by itself.** GitHub starts the bot every ~30–45 minutes (it doesn't honor a 5-minute schedule). Each run then **checks every minute for 40 minutes**, so new candles are seen within about a minute most of the time. The bot replays every candle it missed, so the paper results are never affected; only alert timing is.
- **Daily check-in:** every morning after 8 AM Central you get a short "Good morning, bot is running" summary, so a quiet day never looks broken. Change the hour with `checkin_hour_ct` in `config.json`.
- **Run now:** Actions → paper-bot → **Run workflow**. To backfill on the very first run, type a start date (e.g. `2026-12-01`).
- **Stop:** Actions → paper-bot → **⋯ → Disable workflow**.
- **Cost:** free on a **public** repo. On a private repo, every-5-minutes uses more than the free 2,000 minutes a month. Change `*/5` to `*/30` in `.github/workflows/paper-bot.yml` and it stays free, with the same results and later alerts.

## Run it on your own computer instead
Needs Python 3.9+ and nothing else: `python3 bot.py --loop`. It checks every minute, so alerts come within about a minute.

## How to read the results
- **Wait for 100+ trades per book** before deciding anything. One good week means nothing: Dec 12–16 2026 was a top-2% week.
- **"Gross before fees"** shows whether the signal itself works. **"Net after fees"** shows whether it works on Coinbase.
- The **vision** book needs fees under about 0.02% per side, and Coinbase charges about 0.128%. Expect its net to be negative here even if its gross is positive. That's the reason to trade the rule on micro futures in NinjaTrader instead.

## Settings
`config.json`: contracts, stops, risk, fees and hours for each book. A change applies from the next run.
