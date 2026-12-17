# BTC paper bot: status

Updated Dec 17 05:45 PM CT. Last closed 5-min candle Dec 17 05:40 PM CT, BTC 44,698. **Paper only: no real orders.**

**5-min:** EMA 9 45,073 is below VWAP 45,433.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 3 @ 45,164 (+$13.98 open) | 75 | 29% | -$406.18 | $506.70 | +$100.52 | -$487.45 | 9 |
| trend_filtered | SHORT 3 @ 45,164 (+$13.98 open) | 44 | 32% | -$88.47 | $297.26 | +$208.79 | -$163.36 | 9 |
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
| your_rule | LONG | Dec 16 06:45 PM CT | Dec 17 05:30 PM CT | 44,396 | 45,080 | 6 | +$34.29 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 16 06:35 PM CT | Dec 16 06:45 PM CT | 44,456 | 44,396 | 6 | -$3.14 | opposite cross |
| your_rule | SHORT | Dec 16 06:35 PM CT | Dec 16 06:45 PM CT | 44,456 | 44,396 | 6 | -$3.14 | opposite cross |
| your_rule | LONG | Dec 16 02:35 PM CT | Dec 16 06:35 PM CT | 43,896 | 44,476 | 6 | +$28.05 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 15 04:50 PM CT | Dec 16 02:35 PM CT | 44,946 | 44,121 | 6 | +$42.72 | half at target, rest opposite cross |
| your_rule | SHORT | Dec 16 12:35 AM CT | Dec 16 02:35 PM CT | 44,257 | 43,777 | 6 | +$22.07 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 15 11:05 AM CT | Dec 15 11:50 AM CT | 44,873 | 45,119 | 6 | -$21.53 | opposite cross |
| trend_filtered | SHORT | Dec 15 10:35 AM CT | Dec 15 10:55 AM CT | 44,802 | 45,044 | 6 | -$21.29 | opposite cross |
| your_rule | SHORT | Dec 15 10:35 AM CT | Dec 15 10:55 AM CT | 44,802 | 45,044 | 6 | -$21.29 | opposite cross |
| your_rule | LONG | Dec 15 10:20 AM CT | Dec 15 10:30 AM CT | 45,088 | 44,783 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 15 10:15 AM CT | Dec 15 10:20 AM CT | 44,877 | 45,088 | 6 | -$19.43 | opposite cross |
| your_rule | SHORT | Dec 15 10:15 AM CT | Dec 15 10:20 AM CT | 44,877 | 45,088 | 6 | -$19.43 | opposite cross |
| vision | SHORT | Dec 15 10:15 AM CT | Dec 15 10:15 AM CT | 44,877 | 45,093 | 70 | -$230.21 | stop, -1.0R before fees |
| your_rule | LONG | Dec 15 09:55 AM CT | Dec 15 10:00 AM CT | 45,069 | 44,764 | 6 | -$25.06 | stop |
| vision | SHORT | Dec 15 09:30 AM CT | Dec 15 09:45 AM CT | 44,825 | 44,972 | 60 | -$155.84 | closed back across VWAP, -0.6R before fees |

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
