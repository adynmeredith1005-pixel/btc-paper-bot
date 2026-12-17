# Vision: VWAP + EMA 9 day trading in NinjaTrader

Two files:
- **VisionVwapEma.cs** (indicator): **your alert bot**
  - Runs on any chart or in Market Analyzer, and plots VWAP and the EMA 9.
  - When a setup appears, it shows the plan: direction, stop in ticks, and number of contracts for your $ risk.
  - It sounds an alert for each entry and exit.
  - **It never places orders.**
- **VisionVwapEmaStrategy.cs** (strategy)
  - The same rules, for backtesting in **Strategy Analyzer** and for running in the **Sim101** paper account.
  - It refuses to trade a real account unless you switch on "Allow live account" yourself.

## Start here: what the alerts tell you
The indicator watches every market you give it and pops up an alert (with sound) in NinjaTrader's **Alerts** window. It can also push the same alerts to your phone.

| Alert | What it means | What you do |
|---|---|---|
| 🟡 **GET READY: MES may give a BUY signal…** | The EMA is closing in on VWAP, and that direction is allowed today | Open that market's chart and get your order ready. Don't trade yet |
| 🟢 **BUY NOW: MES… 6 contracts, stop 18 ticks** | Signal confirmed | Market order now: that many contracts, with that stop |
| 🔴 **SHORT NOW: MES… 6 contracts, stop 18 ticks** | Signal confirmed (short) | Sell market now: that many contracts, with that stop |
| ⚪ **EXIT NOW: close your MES LONG…** | A candle closed back across VWAP, the EMA crossed back, or it's 3:55 PM New York | Close the position now. There is no profit target |
| **STOP HIT on MES** | Price hit your stop | Check that your stop order closed you out |
| **MES daily trend changed to…** | Which direction is allowed now (UP = buys only, DOWN = shorts only, NONE = nothing) | Nothing. It's for your information |

**How often:**
- **GET READY:** about once every 2 trading days per market. About half turn into a real signal within 30 minutes.
- **Warning first:** about 8 in 10 real signals get a GET READY before them. This was measured on BTC 2024–2026.
- **Signals:** about 1–2 a week per market.
- **Quiet days:** many days have no signal. That's the filter keeping you out of chop.

### Watch every market in one window (Market Analyzer)
1. **New → Market Analyzer.**
2. Right-click → **Instruments**. Add **MES, MNQ, MYM, M2K, MGC, MCL** (the front month of each).
3. Right-click → **Columns** → **Indicator**:
   - Pick **VisionVwapEma**.
   - Data series: **5 Minute**.
   - **Days to load: 120**.
   - Plot: **Signal**.
   - Click **OK**.
4. **Reading the column:**
   - **1** = BUY now / in a long.
   - **−1** = SHORT now / in a short.
   - **0.5** = get ready to buy.
   - **−0.5** = get ready to short.
   - **0** = nothing.
5. The alerts fire from Market Analyzer too. Keep **New → Alerts Log** open, or turn on phone alerts.

### Phone alerts (optional, free, about 2 minutes)
1. Install the **ntfy** app on your phone.
2. Tap **+** and subscribe to a topic name nobody would guess, e.g. `vision-trades-8h3k29x`. Anyone who knows the name can read the alerts.
3. In the indicator settings, under **4. Alerts → Phone alerts: ntfy topic**, type the same name.

### Your daily routine (one line each)
- **8:30 AM Central:** open NinjaTrader, Market Analyzer, and the Alerts Log.
- **🟡 GET READY:** open that chart and wait.
- **🟢 BUY NOW or 🔴 SHORT NOW:** place the market order, with the contracts and stop from the alert.
- **⚪ EXIT NOW:** close it.
- **3 trades or −2R on a market:** that market is done for the day. The bot stops alerting it.
- **−$450 total in a day:** you're done for the day.

## The rules (one line each)
1. **Trade with the daily trend.**
   - Longs only after a daily close above the 20-day high.
   - Shorts only after a daily close below the 20-day low.
   - No trend, no trade.
2. **Enter on the cross.** A 5-min candle closes with EMA 9 crossing VWAP in the trend direction. Enter at the next candle's open.
3. **Only in New York hours.** Enter from 9:45 AM to 3:30 PM ET (8:45 AM to 2:30 PM Central).
4. **Small stop.** 1 × ATR(14), shown in ticks.
5. **Size from risk.** Contracts = $ risk ÷ stop. Default $150, which is 1% of $15k.
6. **No target: ride it.** Exit when a 5-min candle closes back across VWAP, on an opposite cross, or at 3:55 PM ET.
7. **3 trades a day, stop at −2R.** For $150 risk, that's −$300 a day per market.

## What the research says (honest version)
These are 7 years of 5-min BTC and ETH data, 2020–2026. The rules were picked on 2020–23 and judged on 2024–26.

| | BTC | ETH (never used to pick) |
|---|---|---|
| Trades | 642 (about 92/yr) | 672 |
| Win rate | 21% | 21% |
| Average win / loss | +4.6R / −1.0R | +4.9R / −1.0R |
| Average per trade before fees | +0.23R | +0.25R |
| Without the 10 best trades | negative | negative |
| 2025–2026 | slightly negative | slightly negative |

- **What it is:** you lose small and often, and a few big trend days pay for everything. That's the "little losses, max profit" shape you asked for.
- **Fees:** the edge is thin. It survives fees up to about 0.02% per side.
  - Micro S&P futures cost about 0.002% per side. ✅
  - Coinbase costs about 0.128%. ❌
  - Crypto micro futures: my estimate is about 0.05%. ❌
- **Not tested:** S&P, Nasdaq, gold, oil and other futures. The Strategy Analyzer steps below do that test, on NinjaTrader's own data.

### Warning: the daily trend filter worked on crypto, NOT on stock indexes
I checked the daily trend rule (20-day breakout / 10-day exit) on 26 years of daily futures data from Yahoo (2000–2026).

| Next day's move, in ATRs, 2016–2026 | MES (S&P) | MNQ (Nasdaq) | MYM (Dow) | M2K (Russell) | MGC (gold) | MCL (oil) |
|---|---|---|---|---|---|---|
| After an **up**-trend signal | +0.038 | +0.044 | +0.032 | +0.016 | +0.045 | +0.027 |
| After a **down**-trend signal | **+0.054** | **+0.056** | **+0.048** | **+0.022** | **+0.030** | −0.003 |
| Trend long-only Sharpe vs buy & hold | 0.69 vs 0.81 | 0.77 vs 0.98 | 0.57 vs 0.76 | 0.26 vs 0.21 | 0.60 vs 0.86 | 0.39 vs 0.26 |

- **Downtrends:** on stock indexes and gold, the next day was *up* on average even in a daily downtrend. Indexes snap back; crypto keeps trending. 2000–2015 showed the same.
- **Shorting:** shorting an index because its daily trend is down has had no edge.
- **Oil:** it's the only market where the daily trend sorted direction at all, and only in 2016–2026.
- **What to do:**
  - In Strategy Analyzer, test each index market with **"Use daily trend filter" ON and OFF**.
  - Be extra skeptical of **index shorts**.
  - If longs-only does better on an index, stop taking its short plans.

## Install (5 minutes)
1. In NinjaTrader: **New → NinjaScript Editor**.
2. Under **Indicators**, right-click and choose **New Indicator**. Name it `VisionVwapEma`. Replace all the text with **VisionVwapEma.cs**. Press **F5** to compile.
3. Under **Strategies**, do the same with **VisionVwapEmaStrategy.cs**.
4. If F5 shows an error, copy the error line and send it to me. I couldn't compile these here, because NinjaTrader only runs on Windows.

## Chart settings
- **Bar type:** 5 Minute.
- **Trading hours:** the instrument's default (e.g. "CME US Index Futures ETH"). VWAP then resets each evening at the session open, like your Coinbase chart did.
- **Days to load:** **120**. The daily trend needs at least 21 days, and more history fills the stats panel.
- **Add indicator:** VisionVwapEma.
  - Defaults: Risk per trade $150, Max contracts 10, Stop = ATR × 1.
  - Switches: "Use daily trend filter" and "Allow shorts" are both ON by default. See the stock-index warning above.
  - The panel in the top right shows the daily trend, your position, and the last plan.
  - Arrows mark planned entries. Gray dots mark crosses it skipped, with the reason (wrong trend, limit hit).

## Markets to watch ("max exposure")
| Market | Symbol | $ per point | Notes |
|---|---|---|---|
| S&P 500 | **MES** | $5 | Main market, cheapest fees |
| Nasdaq 100 | **MNQ** | $2 | Moves more, bigger stops |
| Dow | **MYM** | $0.50 | |
| Russell 2000 | **M2K** | $5 | |
| Gold | **MGC** | $10 | |
| Crude oil | **MCL** | $100 | Volatile around 9:30 AM ET inventory reports on Wednesdays |
| Bitcoin | MBT | 0.1 BTC | **Only after a Strategy Analyzer test.** The edge died at crypto-level fees. |

**Watch them all in one window:** open **Market Analyzer** and add the instruments. Add a column: **Indicator → VisionVwapEma → plot "Signal"**, on a 5 Minute series. The column shows **1** for a long plan, **−1** for a short plan, and **0** for nothing.

**Total risk cap:** with 6 markets, a bad day could hit −2R in each. Keep your own rule: **stop all trading after −$450 in a day** (3% of $15k).

## Step 1: test every market yourself (Strategy Analyzer)
1. **New → Strategy Analyzer.**
2. **Settings:**
   - Strategy: VisionVwapEmaStrategy.
   - Instrument: MES (then repeat for each market).
   - Type: 5 Minute.
   - Dates: **2019-01-01 to today**.
3. **Costs:**
   - Commission: pick your broker's template, e.g. NinjaTrader Brokerage micros.
   - **Slippage: 1 tick.**
4. **Run.**
5. **Write down:** Net profit, Total trades, Profit factor, and Max drawdown.
6. **Run it again in two halves:** 2019–2022, then 2023–today.
7. **Keep a market only if both halves are profitable after commissions.**
8. **For index markets, try only two variations:**
   - "Use daily trend filter" ON vs OFF.
   - "Allow shorts" ON vs OFF.
   - Keep a variation only if it's profitable in **both** halves.
9. **Don't change anything else to make a market look good.** That's how the 561 tuned versions of your first rule all failed on new data.

The Output window (**New → NinjaScript Output**) also prints each run's win rate, average win and loss in R, and total R.

## Step 2: four weeks in Sim
1. On each market that passed, run **VisionVwapEmaStrategy** on the chart with Account **Sim101**.
2. **Leave "Allow live account" OFF.**
3. Alongside it, follow the indicator's plans by hand in Sim101, so you practice the routine.

## Step 3: trading it by hand (when you decide to)
1. **Make an ATM template:** in Chart Trader, set **ATM strategy → Custom**: **Stop loss = the ticks from the panel**, **no profit target**. Save it as "Vision".
2. **When the alert says BUY NOW or SHORT NOW:** set the quantity to the alert's contracts, choose the "Vision" ATM (stop ticks from the alert), and click **Buy Mkt** or **Sell Mkt** right away.
3. **When the alert says EXIT NOW:** click **Close** right away. Don't wait for a target; there isn't one.
4. **Track your results in R** (1R = $150). After 50 trades, compare with the table above.

## Memory aids
- **Trend first, cross second.**
- **Small stop, no target, VWAP decides.**
- **Three and done, or −2R and done.**
- **Test it in Strategy Analyzer before you trust it, and Sim before you pay for it.**
- **Fees decide everything: micros yes, Coinbase no.**
- **Yellow = look, green or red = act, white = out.**
