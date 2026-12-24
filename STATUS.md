# BTC paper bot: status

Updated Dec 23 07:10 PM CT. Last closed 5-min candle Dec 23 07:05 PM CT, BTC 47,049. **Paper only: no real orders.**

**5-min:** EMA 9 46,990 is below VWAP 46,991.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 6 @ 46,908 (-$8.46 open) | 102 | 30% | -$637.65 | $689.11 | +$51.46 | -$637.65 | 9 |
| trend_filtered | SHORT 6 @ 46,908 (-$8.46 open) | 62 | 34% | -$234.44 | $418.87 | +$184.43 | -$242.50 | 9 |
| vision | flat | 9 | 11% | -$1,445.63 | $847.88 | -$597.75 | -$1,661.56 | 7 |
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
| your_rule | LONG | Dec 23 06:15 PM CT | Dec 23 06:55 PM CT | 46,963 | 46,908 | 6 | -$10.04 | opposite cross |
| trend_filtered | SHORT | Dec 23 05:05 PM CT | Dec 23 05:20 PM CT | 46,898 | 47,001 | 6 | -$12.95 | opposite cross |
| trend_filtered | SHORT | Dec 23 03:25 PM CT | Dec 23 04:05 PM CT | 46,820 | 47,125 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 23 07:20 AM CT | Dec 23 01:40 PM CT | 47,188 | 46,834 | 6 | +$14.50 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 23 03:30 AM CT | Dec 23 06:25 AM CT | 47,114 | 47,334 | 6 | -$19.98 | opposite cross |
| your_rule | SHORT | Dec 23 03:30 AM CT | Dec 23 06:25 AM CT | 47,114 | 47,334 | 6 | -$19.98 | opposite cross |
| your_rule | LONG | Dec 23 03:10 AM CT | Dec 23 03:30 AM CT | 47,339 | 47,114 | 6 | -$20.23 | opposite cross |
| trend_filtered | SHORT | Dec 23 02:45 AM CT | Dec 23 03:10 AM CT | 47,186 | 47,339 | 6 | -$15.92 | opposite cross |
| your_rule | SHORT | Dec 23 02:45 AM CT | Dec 23 03:10 AM CT | 47,186 | 47,339 | 6 | -$15.92 | opposite cross |
| your_rule | LONG | Dec 23 01:25 AM CT | Dec 23 02:45 AM CT | 47,367 | 47,186 | 6 | -$17.62 | opposite cross |
| trend_filtered | SHORT | Dec 22 06:55 PM CT | Dec 23 01:25 AM CT | 47,438 | 47,102 | 6 | +$13.37 | half at target, rest opposite cross |
| your_rule | SHORT | Dec 22 06:55 PM CT | Dec 23 01:25 AM CT | 47,438 | 47,102 | 6 | +$13.37 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 22 11:15 AM CT | Dec 22 01:50 PM CT | 45,141 | 45,446 | 6 | -$25.06 | stop |
| vision | SHORT | Dec 22 11:15 AM CT | Dec 22 12:45 PM CT | 45,141 | 45,257 | 135 | -$308.05 | stop, -1.0R before fees |
| trend_filtered | SHORT | Dec 22 07:05 AM CT | Dec 22 08:30 AM CT | 45,140 | 45,445 | 6 | -$25.06 | stop |

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
