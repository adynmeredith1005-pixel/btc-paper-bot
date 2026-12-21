# BTC paper bot: status

Updated Dec 21 06:50 AM CT. Last closed 5-min candle Dec 21 06:45 AM CT, BTC 45,070. **Paper only: no real orders.**

**5-min:** EMA 9 45,056 is below VWAP 45,589.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 6 @ 45,504 (+$26.08 open) | 89 | 31% | -$483.74 | $601.28 | +$117.54 | -$487.45 | 9 |
| trend_filtered | SHORT 6 @ 45,504 (+$26.08 open) | 51 | 35% | -$116.92 | $344.56 | +$227.63 | -$163.36 | 9 |
| vision | flat | 8 | 12% | -$1,137.58 | $695.87 | -$441.71 | -$1,353.51 | 6 |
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
| your_rule | LONG | Dec 21 12:40 AM CT | Dec 21 02:15 AM CT | 45,911 | 45,606 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 20 03:40 PM CT | Dec 21 12:40 AM CT | 46,293 | 45,802 | 6 | +$22.68 | half at target, rest opposite cross |
| your_rule | SHORT | Dec 20 03:40 PM CT | Dec 21 12:40 AM CT | 46,293 | 45,802 | 6 | +$22.68 | half at target, rest opposite cross |
| your_rule | LONG | Dec 20 11:10 AM CT | Dec 20 03:35 PM CT | 46,774 | 46,469 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 20 08:25 AM CT | Dec 20 10:50 AM CT | 46,464 | 46,769 | 6 | -$25.06 | stop |
| your_rule | SHORT | Dec 20 08:25 AM CT | Dec 20 10:50 AM CT | 46,464 | 46,769 | 6 | -$25.06 | stop |
| your_rule | LONG | Dec 20 07:15 AM CT | Dec 20 08:00 AM CT | 47,075 | 46,770 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 19 08:10 PM CT | Dec 20 07:10 AM CT | 46,773 | 46,625 | 6 | +$2.09 | half at target, rest stop |
| your_rule | SHORT | Dec 19 08:10 PM CT | Dec 20 07:10 AM CT | 46,773 | 46,625 | 6 | +$2.09 | half at target, rest stop |
| your_rule | LONG | Dec 18 06:55 PM CT | Dec 19 08:10 PM CT | 46,143 | 46,758 | 6 | +$30.14 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 18 06:10 PM CT | Dec 18 06:30 PM CT | 45,785 | 46,090 | 6 | -$25.06 | stop |
| your_rule | SHORT | Dec 18 06:10 PM CT | Dec 18 06:30 PM CT | 45,785 | 46,090 | 6 | -$25.06 | stop |
| your_rule | LONG | Dec 18 09:10 AM CT | Dec 18 06:10 PM CT | 44,868 | 45,627 | 6 | +$38.77 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 17 08:10 PM CT | Dec 18 08:45 AM CT | 44,898 | 44,750 | 6 | +$2.09 | half at target, rest stop |
| your_rule | SHORT | Dec 17 08:10 PM CT | Dec 18 08:45 AM CT | 44,898 | 44,750 | 6 | +$2.09 | half at target, rest stop |

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
