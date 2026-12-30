# BTC paper bot: status

Updated Dec 29 07:30 PM CT. Last closed 5-min candle Dec 29 07:25 PM CT, BTC 48,086. **Paper only: no real orders.**

**5-min:** EMA 9 48,045 is above VWAP 48,043.

**Daily trend rule (Donchian 20/10):** CASH. Trend rules long: 0 of 8 (none).

| Book | Position | Trades | Win rate | Net after fees | Fees paid | Gross before fees | Max drawdown | Longest losing streak |
|---|---|---|---|---|---|---|---|---|
| your_rule | SHORT 6 @ 47,949 (-$8.23 open) | 128 | 27% | -$957.32 | $864.77 | -$92.56 | -$986.26 | 9 |
| trend_filtered | SHORT 6 @ 47,949 (-$8.23 open) | 78 | 31% | -$423.30 | $526.97 | +$103.66 | -$470.24 | 9 |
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
| your_rule | LONG | Dec 29 06:20 PM CT | Dec 29 07:10 PM CT | 48,002 | 47,949 | 6 | -$9.93 | opposite cross |
| trend_filtered | SHORT | Dec 29 12:50 AM CT | Dec 29 06:20 PM CT | 48,923 | 48,162 | 6 | +$38.87 | half at target, rest opposite cross |
| your_rule | SHORT | Dec 29 12:50 AM CT | Dec 29 06:20 PM CT | 48,923 | 48,162 | 6 | +$38.87 | half at target, rest opposite cross |
| your_rule | LONG | Dec 28 09:40 PM CT | Dec 29 12:50 AM CT | 49,029 | 48,923 | 6 | -$13.12 | opposite cross |
| trend_filtered | SHORT | Dec 28 08:05 PM CT | Dec 28 09:40 PM CT | 48,829 | 49,029 | 6 | -$18.77 | opposite cross |
| your_rule | SHORT | Dec 28 08:05 PM CT | Dec 28 09:40 PM CT | 48,829 | 49,029 | 6 | -$18.77 | opposite cross |
| your_rule | LONG | Dec 28 07:20 PM CT | Dec 28 08:05 PM CT | 49,047 | 48,829 | 6 | -$19.87 | opposite cross |
| trend_filtered | SHORT | Dec 28 10:30 AM CT | Dec 28 11:00 AM CT | 48,237 | 48,598 | 6 | -$28.38 | opposite cross |
| your_rule | SHORT | Dec 28 10:30 AM CT | Dec 28 11:00 AM CT | 48,237 | 48,598 | 6 | -$28.38 | opposite cross |
| vision | SHORT | Dec 28 10:30 AM CT | Dec 28 10:35 AM CT | 48,237 | 48,362 | 125 | -$297.00 | stop, -1.0R before fees |
| your_rule | LONG | Dec 28 07:35 AM CT | Dec 28 08:40 AM CT | 48,638 | 48,333 | 6 | -$25.06 | stop |
| trend_filtered | SHORT | Dec 27 07:25 PM CT | Dec 28 07:35 AM CT | 49,023 | 48,531 | 6 | +$22.77 | half at target, rest opposite cross |
| your_rule | SHORT | Dec 27 07:25 PM CT | Dec 28 07:35 AM CT | 49,023 | 48,531 | 6 | +$22.77 | half at target, rest opposite cross |
| your_rule | LONG | Dec 27 07:15 PM CT | Dec 27 07:25 PM CT | 49,143 | 49,023 | 6 | -$13.95 | opposite cross |
| trend_filtered | SHORT | Dec 27 06:40 PM CT | Dec 27 07:05 PM CT | 49,100 | 49,405 | 6 | -$25.06 | stop |

## Read this before trusting any number here
- A few weeks of paper results is a small sample. In the 1-year backtest, one good week (Dec 12-16) looked great and the year lost.
- Compare *your_rule* with *trend_filtered*. If neither beats zero after fees over 100+ trades, the setup has no edge.
