# BTC paper bot: status

Updated Dec 29 10:45 PM CT. Last closed 5-min candle Dec 29 10:40 PM CT, BTC 47,937. **Paper only: no real orders.**

**5-min:** EMA 9 47,921 is below VWAP 48,048.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 6 @ 47,856 (-$4.84 open) | 132 | 27% | -$1,042.45 | $891.79 | -$150.66 | -$1,042.45 | 9 |
| trend_filtered | SHORT 6 @ 47,856 (-$4.84 open) | 80 | 30% | -$463.66 | $540.48 | +$76.82 | -$471.72 | 9 |
| vision | flat | 11 | 9% | -$1,971.62 | $1,065.20 | -$906.42 | -$2,187.56 | 9 |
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
| your_rule | LONG | Dec 29 09:00 PM CT | Dec 29 09:50 PM CT | 48,180 | 47,875 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 29 08:50 PM CT | Dec 29 09:00 PM CT | 47,962 | 48,180 | 6 | -$19.86 | opposite cross |
| your_rule | SHORT | Dec 29 08:50 PM CT | Dec 29 09:00 PM CT | 47,962 | 48,180 | 6 | -$19.86 | opposite cross |
| your_rule | LONG | Dec 29 07:30 PM CT | Dec 29 08:50 PM CT | 48,178 | 47,962 | 6 | -$19.71 | opposite cross |
| trend_filtered | SHORT | Dec 29 07:10 PM CT | Dec 29 07:30 PM CT | 47,949 | 48,178 | 6 | -$20.50 | opposite cross |
| your_rule | SHORT | Dec 29 07:10 PM CT | Dec 29 07:30 PM CT | 47,949 | 48,178 | 6 | -$20.50 | opposite cross |
| your_rule | LONG | Dec 29 06:20 PM CT | Dec 29 07:10 PM CT | 48,002 | 47,949 | 6 | -$9.93 | opposite cross |
| trend_filtered | SHORT | Dec 29 12:50 AM CT | Dec 29 06:20 PM CT | 48,923 | 48,162 | 6 | +$38.87 | half at target, rest opposite cross |
| your_rule | SHORT | Dec 29 12:50 AM CT | Dec 29 06:20 PM CT | 48,923 | 48,162 | 6 | +$38.87 | half at target, rest opposite cross |
| your_rule | LONG | Dec 28 09:40 PM CT | Dec 29 12:50 AM CT | 49,029 | 48,923 | 6 | -$13.12 | opposite cross |
| trend_filtered | SHORT | Dec 28 08:05 PM CT | Dec 28 09:40 PM CT | 48,829 | 49,029 | 6 | -$18.77 | opposite cross |
| your_rule | SHORT | Dec 28 08:05 PM CT | Dec 28 09:40 PM CT | 48,829 | 49,029 | 6 | -$18.77 | opposite cross |
| your_rule | LONG | Dec 28 07:20 PM CT | Dec 28 08:05 PM CT | 49,047 | 48,829 | 6 | -$19.87 | opposite cross |
| trend_filtered | SHORT | Dec 28 10:30 AM CT | Dec 28 11:00 AM CT | 48,237 | 48,598 | 6 | -$28.38 | opposite cross |
| your_rule | SHORT | Dec 28 10:30 AM CT | Dec 28 11:00 AM CT | 48,237 | 48,598 | 6 | -$28.38 | opposite cross |

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
