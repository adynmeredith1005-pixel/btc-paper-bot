# BTC paper bot: status

Updated Dec 18 06:30 PM CT. Last closed 5-min candle Dec 18 06:25 PM CT, BTC 45,738. **Paper only: no real orders.**

**5-min:** EMA 9 45,745 is below VWAP 45,761.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 6 @ 45,785 (+$2.81 open) | 81 | 31% | -$413.38 | $547.24 | +$133.85 | -$487.45 | 9 |
| trend_filtered | SHORT 6 @ 45,785 (+$2.81 open) | 47 | 34% | -$91.59 | $317.53 | +$225.94 | -$163.36 | 9 |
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
| your_rule | LONG | Dec 18 09:10 AM CT | Dec 18 06:10 PM CT | 44,868 | 45,627 | 6 | +$38.77 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 17 08:10 PM CT | Dec 18 08:45 AM CT | 44,898 | 44,750 | 6 | +$2.09 | half at target, rest stop |
| your_rule | SHORT | Dec 17 08:10 PM CT | Dec 18 08:45 AM CT | 44,898 | 44,750 | 6 | +$2.09 | half at target, rest stop |
| your_rule | LONG | Dec 17 07:05 PM CT | Dec 17 08:10 PM CT | 45,219 | 44,898 | 6 | -$26.05 | opposite cross |
| trend_filtered | SHORT | Dec 17 06:45 PM CT | Dec 17 07:05 PM CT | 45,118 | 45,219 | 6 | -$12.80 | opposite cross |
| your_rule | SHORT | Dec 17 06:45 PM CT | Dec 17 07:05 PM CT | 45,118 | 45,219 | 6 | -$12.80 | opposite cross |
| your_rule | LONG | Dec 17 06:30 PM CT | Dec 17 06:45 PM CT | 45,286 | 45,118 | 6 | -$16.81 | opposite cross |
| trend_filtered | SHORT | Dec 17 05:30 PM CT | Dec 17 06:30 PM CT | 45,164 | 44,925 | 6 | +$7.59 | half at target, rest opposite cross |
| your_rule | SHORT | Dec 17 05:30 PM CT | Dec 17 06:30 PM CT | 45,164 | 44,925 | 6 | +$7.59 | half at target, rest opposite cross |
| your_rule | LONG | Dec 16 06:45 PM CT | Dec 17 05:30 PM CT | 44,396 | 45,080 | 6 | +$34.29 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 16 06:35 PM CT | Dec 16 06:45 PM CT | 44,456 | 44,396 | 6 | -$3.14 | opposite cross |
| your_rule | SHORT | Dec 16 06:35 PM CT | Dec 16 06:45 PM CT | 44,456 | 44,396 | 6 | -$3.14 | opposite cross |
| your_rule | LONG | Dec 16 02:35 PM CT | Dec 16 06:35 PM CT | 43,896 | 44,476 | 6 | +$28.05 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 15 04:50 PM CT | Dec 16 02:35 PM CT | 44,946 | 44,121 | 6 | +$42.72 | half at target, rest opposite cross |
| your_rule | SHORT | Dec 16 12:35 AM CT | Dec 16 02:35 PM CT | 44,257 | 43,777 | 6 | +$22.07 | half at target, rest opposite cross |

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
