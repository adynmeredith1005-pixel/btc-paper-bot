# BTC paper bot: status

Updated Jan 02 12:30 AM CT. Last closed 5-min candle Jan 02 12:25 AM CT, BTC 46,933. **Paper only: no real orders.**

**5-min:** EMA 9 46,895 is below VWAP 46,925.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 6 @ 46,774 (-$9.53 open) | 144 | 25% | -$1,259.16 | $972.86 | -$286.29 | -$1,259.16 | 10 |
| trend_filtered | SHORT 6 @ 46,774 (-$9.53 open) | 88 | 28% | -$544.91 | $594.53 | +$49.62 | -$632.15 | 9 |
| vision | flat | 14 | 29% | -$227.95 | $1,627.07 | +$1,399.12 | -$2,187.56 | 9 |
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
| your_rule | LONG | Jan 01 06:50 PM CT | Jan 01 11:35 PM CT | 46,852 | 46,774 | 6 | -$11.40 | opposite cross |
| trend_filtered | SHORT | Jan 01 12:10 PM CT | Jan 01 06:50 PM CT | 49,116 | 47,684 | 6 | +$79.17 | half at target, rest opposite cross |
| your_rule | SHORT | Jan 01 06:45 PM CT | Jan 01 06:50 PM CT | 46,629 | 46,852 | 6 | -$20.15 | opposite cross |
| vision | SHORT | Jan 01 12:10 PM CT | Jan 01 03:00 PM CT | 49,116 | 48,806 | 253 | +$498.36 | end of NY day, +5.2R before fees |
| trend_filtered | SHORT | Jan 01 08:45 AM CT | Jan 01 11:10 AM CT | 48,906 | 49,211 | 6 | -$25.06 | stop |
| your_rule | SHORT | Jan 01 08:45 AM CT | Jan 01 11:10 AM CT | 48,906 | 49,211 | 6 | -$25.06 | stop |
| your_rule | LONG | Jan 01 12:35 AM CT | Jan 01 08:35 AM CT | 49,367 | 49,062 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 31 10:10 PM CT | Jan 01 12:35 AM CT | 49,151 | 49,367 | 6 | -$19.74 | opposite cross |
| your_rule | SHORT | Dec 31 10:10 PM CT | Jan 01 12:35 AM CT | 49,151 | 49,367 | 6 | -$19.74 | opposite cross |
| your_rule | LONG | Dec 31 08:45 PM CT | Dec 31 10:10 PM CT | 49,229 | 49,151 | 6 | -$11.45 | opposite cross |
| vision | SHORT | Dec 31 08:55 AM CT | Dec 31 03:00 PM CT | 50,613 | 49,213 | 95 | +$1,222.83 | end of NY day, +8.9R before fees |
| trend_filtered | SHORT | Dec 31 08:25 AM CT | Dec 31 08:30 AM CT | 50,691 | 50,996 | 6 | -$25.06 | stop |
| your_rule | LONG | Dec 31 08:15 AM CT | Dec 31 08:25 AM CT | 50,958 | 50,691 | 6 | -$22.73 | opposite cross |
| trend_filtered | SHORT | Dec 31 07:30 AM CT | Dec 31 08:15 AM CT | 50,813 | 50,958 | 6 | -$15.40 | opposite cross |
| your_rule | SHORT | Dec 31 07:30 AM CT | Dec 31 08:15 AM CT | 50,813 | 50,958 | 6 | -$15.40 | opposite cross |

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
