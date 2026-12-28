# BTC paper bot: status

Updated Dec 27 07:05 PM CT. Last closed 5-min candle Dec 27 07:00 PM CT, BTC 49,161. **Paper only: no real orders.**

**5-min:** EMA 9 49,121 is below VWAP 49,138.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 6 @ 49,100 (-$3.70 open) | 118 | 28% | -$864.83 | $797.21 | -$67.62 | -$864.83 | 9 |
| trend_filtered | SHORT 6 @ 49,100 (-$3.70 open) | 73 | 30% | -$412.74 | $493.19 | +$80.45 | -$420.80 | 9 |
| vision | flat | 10 | 10% | -$1,674.62 | $924.45 | -$750.18 | -$1,890.56 | 8 |
| daily_trend | flat | 0 | - | +$0.00 | $0.00 | +$0.00 | +$0.00 | 0 |

Paper trading since Nov 30 06:00 PM CT.

## Book rules
- **your_rule**: Your CLAUDE.md rule. EMA 9 / VWAP cross on 5-min, both directions. 6 contracts, stop 300 pts, half off at +600, rest at the opposite cross, stop for the day at -$60.
- **trend_filtered**: Same as your_rule, but longs only when the daily trend rule is LONG and shorts only when it is CASH. Untested idea: this is what the paper run is for.
- **vision**: Same rules as the NinjaTrader indicator VisionVwapEma: EMA 9 / VWAP cross only in the daily-trend direction (Donchian 20/10, long and short), entries 9:45 AM-3:30 PM New York, stop 1 x ATR(14), no target, exit when a candle closes back across VWAP, flat by 3:55 PM NY, max 3 trades and -2R a day. Risk $150 a trade. On Coinbase fees this rule is expected to lose (it needs fees under about 0.02% a side): watch the 'Gross before fees' column.
- **daily_trend**: Donchian 20/10 on the daily chart: long when BTC closes above the 20-day high, cash when it closes below the 10-day low. Sized at $15,000, no leverage. The one rule that held up in the 2018-2026 test.

## Last 15 paper trades

| Book | Side | In | Out | Entry | Exit | Qty | P&L | Why |
|---|---|---|---|---|---|---|---|---|
| trend_filtered | SHORT | Dec 27 03:40 PM CT | Dec 27 04:05 PM CT | 49,498 | 49,803 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 26 10:45 PM CT | Dec 27 12:40 AM CT | 49,203 | 49,301 | 6 | -$12.66 | opposite cross |
| your_rule | SHORT | Dec 26 10:45 PM CT | Dec 27 12:40 AM CT | 49,203 | 49,301 | 6 | -$12.66 | opposite cross |
| your_rule | LONG | Dec 26 09:50 PM CT | Dec 26 10:45 PM CT | 49,282 | 49,203 | 6 | -$11.53 | opposite cross |
| trend_filtered | SHORT | Dec 26 06:50 PM CT | Dec 26 09:50 PM CT | 49,294 | 49,282 | 6 | -$6.03 | opposite cross |
| your_rule | SHORT | Dec 26 06:50 PM CT | Dec 26 09:50 PM CT | 49,294 | 49,282 | 6 | -$6.03 | opposite cross |
| your_rule | LONG | Dec 26 06:30 PM CT | Dec 26 06:50 PM CT | 49,393 | 49,294 | 6 | -$12.70 | opposite cross |
| trend_filtered | SHORT | Dec 26 03:35 PM CT | Dec 26 06:20 PM CT | 49,125 | 49,430 | 6 | -$25.06 | stop |
| your_rule | SHORT | Dec 26 03:35 PM CT | Dec 26 06:20 PM CT | 49,125 | 49,430 | 6 | -$25.06 | stop |
| your_rule | LONG | Dec 26 07:15 AM CT | Dec 26 03:35 PM CT | 49,364 | 49,125 | 6 | -$21.11 | opposite cross |
| trend_filtered | SHORT | Dec 25 08:55 PM CT | Dec 26 07:15 AM CT | 49,472 | 49,118 | 6 | +$14.49 | half at target, rest opposite cross |
| your_rule | SHORT | Dec 25 08:55 PM CT | Dec 26 07:15 AM CT | 49,472 | 49,118 | 6 | +$14.49 | half at target, rest opposite cross |
| your_rule | LONG | Dec 25 07:20 PM CT | Dec 25 08:50 PM CT | 49,885 | 49,580 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 25 07:10 PM CT | Dec 25 07:20 PM CT | 49,774 | 49,885 | 6 | -$13.42 | opposite cross |
| your_rule | SHORT | Dec 25 07:10 PM CT | Dec 25 07:20 PM CT | 49,774 | 49,885 | 6 | -$13.42 | opposite cross |

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
