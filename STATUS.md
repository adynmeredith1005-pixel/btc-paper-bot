# BTC paper bot: status

Updated Dec 31 04:00 AM CT. Last closed 5-min candle Dec 31 03:55 AM CT, BTC 50,819. **Paper only: no real orders.**

**5-min:** EMA 9 50,838 is below VWAP 50,890.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 6 @ 50,669 (-$8.98 open) | 134 | 27% | -$1,063.30 | $905.30 | -$158.00 | -$1,067.51 | 9 |
| trend_filtered | SHORT 6 @ 50,669 (-$8.98 open) | 82 | 29% | -$513.77 | $553.99 | +$40.22 | -$521.83 | 9 |
| vision | flat | 12 | 17% | -$1,949.14 | $1,235.22 | -$713.91 | -$2,187.56 | 9 |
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
| your_rule | LONG | Dec 30 06:45 PM CT | Dec 31 03:30 AM CT | 50,904 | 51,087 | 6 | +$4.20 | half at target, rest opposite cross |
| trend_filtered | SHORT | Dec 30 12:00 PM CT | Dec 30 03:30 PM CT | 48,354 | 48,659 | 6 | -$25.06 | stop |
| vision | SHORT | Dec 30 12:00 PM CT | Dec 30 03:00 PM CT | 48,354 | 48,226 | 151 | +$22.48 | end of NY day, +1.3R before fees |
| trend_filtered | SHORT | Dec 29 09:55 PM CT | Dec 29 11:10 PM CT | 47,856 | 48,161 | 6 | -$25.06 | stop |
| your_rule | SHORT | Dec 29 09:55 PM CT | Dec 29 11:10 PM CT | 47,856 | 48,161 | 6 | -$25.06 | stop |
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

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
