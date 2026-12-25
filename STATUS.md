# BTC paper bot: status

Updated Dec 25 07:35 AM CT. Last closed 5-min candle Dec 25 07:30 AM CT, BTC 49,619. **Paper only: no real orders.**

**5-min:** EMA 9 49,737 is below VWAP 49,779.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 6 @ 49,543 (-$4.57 open) | 107 | 30% | -$701.64 | $722.89 | +$21.25 | -$715.44 | 9 |
| trend_filtered | SHORT 6 @ 49,543 (-$4.57 open) | 66 | 32% | -$319.95 | $445.90 | +$125.95 | -$328.02 | 9 |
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
| your_rule | LONG | Dec 24 11:05 PM CT | Dec 25 07:30 AM CT | 49,458 | 49,800 | 6 | +$13.80 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 24 09:15 PM CT | Dec 24 11:05 PM CT | 49,221 | 49,458 | 6 | -$20.95 | opposite cross |
| your_rule | SHORT | Dec 24 09:15 PM CT | Dec 24 11:05 PM CT | 49,221 | 49,458 | 6 | -$20.95 | opposite cross |
| trend_filtered | SHORT | Dec 24 01:10 PM CT | Dec 24 04:05 PM CT | 48,378 | 48,683 | 6 | -$25.06 | stop |
| vision | SHORT | Dec 24 01:10 PM CT | Dec 24 02:55 PM CT | 48,378 | 48,603 | 68 | -$229.00 | stop, -1.0R before fees |
| trend_filtered | SHORT | Dec 23 09:35 PM CT | Dec 23 10:15 PM CT | 46,949 | 47,165 | 6 | -$19.76 | opposite cross |
| your_rule | SHORT | Dec 23 09:35 PM CT | Dec 23 10:15 PM CT | 46,949 | 47,165 | 6 | -$19.76 | opposite cross |
| your_rule | LONG | Dec 23 07:15 PM CT | Dec 23 09:35 PM CT | 47,125 | 46,949 | 6 | -$17.34 | opposite cross |
| trend_filtered | SHORT | Dec 23 06:55 PM CT | Dec 23 07:15 PM CT | 46,908 | 47,125 | 6 | -$19.75 | opposite cross |
| your_rule | SHORT | Dec 23 06:55 PM CT | Dec 23 07:15 PM CT | 46,908 | 47,125 | 6 | -$19.75 | opposite cross |
| your_rule | LONG | Dec 23 06:15 PM CT | Dec 23 06:55 PM CT | 46,963 | 46,908 | 6 | -$10.04 | opposite cross |
| trend_filtered | SHORT | Dec 23 05:05 PM CT | Dec 23 05:20 PM CT | 46,898 | 47,001 | 6 | -$12.95 | opposite cross |
| trend_filtered | SHORT | Dec 23 03:25 PM CT | Dec 23 04:05 PM CT | 46,820 | 47,125 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 23 07:20 AM CT | Dec 23 01:40 PM CT | 47,188 | 46,834 | 6 | +$14.50 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 23 03:30 AM CT | Dec 23 06:25 AM CT | 47,114 | 47,334 | 6 | -$19.98 | opposite cross |

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
