// VisionVwapEmaStrategy: the same rules as the VisionVwapEma indicator, as a strategy, so you can
//   (1) backtest it in Strategy Analyzer on any market with your real commissions, and
//   (2) run it in the Sim101 (paper) account.
//
// SAFETY: it refuses to trade any account that is not Sim / Playback / Backtest unless you turn
// on "Allow live account" yourself. Leave it off until the Strategy Analyzer and a month of Sim
// both show a profit after commissions.
//
// Rules: see VisionVwapEma.cs. Results print to the NinjaScript Output window in R
// (1R = the stop distance), so you can compare markets fairly.
#region Using declarations
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Media;
using System.Xml.Serialization;
using NinjaTrader.Cbi;
using NinjaTrader.Data;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.NinjaScript;
using NinjaTrader.NinjaScript.DrawingTools;
using NinjaTrader.NinjaScript.Indicators;
#endregion

namespace NinjaTrader.NinjaScript.Strategies
{
    public class VisionVwapEmaStrategy : Strategy
    {
        private double pv, vv, vwap;
        private int prevSide;
        private EMA ema;
        private ATR atr;
        private int donLong, donShort;
        private TimeZoneInfo eastern;
        private int tradesToday;
        private double rToday, rTotal, lastDist;
        private int nTrades, nWins, lastTradeCount;
        private double sumWinR, sumLossR;
        private DateTime nyDay = DateTime.MinValue;
        private bool blocked;

        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description = "VWAP / EMA 9 cross with daily trend filter, 1 ATR stop, VWAP exit. Sim / backtest by default.";
                Name = "VisionVwapEmaStrategy";
                Calculate = Calculate.OnBarClose;
                EntriesPerDirection = 1;
                EntryHandling = EntryHandling.AllEntries;
                IsExitOnSessionCloseStrategy = true;
                ExitOnSessionCloseSeconds = 30;
                BarsRequiredToTrade = 20;
                StartBehavior = StartBehavior.WaitUntilFlat;
                TraceOrders = false;

                EmaPeriod = 9;
                AtrPeriod = 14;
                StopAtr = 1.0;
                RiskDollars = 150;
                MaxContracts = 10;
                UseTrendFilter = true;
                AllowShorts = true;
                DonchianEntryDays = 20;
                DonchianExitDays = 10;
                UseSessionFilter = true;
                EntryStartHHMM = 945;
                EntryEndHHMM = 1530;
                FlatHHMM = 1555;
                MaxTradesPerDay = 3;
                DailyLossR = 2.0;
                AllowLiveAccount = false;
            }
            else if (State == State.Configure)
            {
                AddDataSeries(BarsPeriodType.Day, 1);
            }
            else if (State == State.DataLoaded)
            {
                ema = EMA(BarsArray[0], EmaPeriod);
                atr = ATR(BarsArray[0], AtrPeriod);
                AddChartIndicator(ema);
                try { eastern = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"); }
                catch { eastern = TimeZoneInfo.Local; }
                string acct = Account != null ? Account.Name : "";
                bool paper = acct.StartsWith("Sim") || acct.StartsWith("Playback") || acct == "Backtest" || acct == "";
                blocked = !paper && !AllowLiveAccount;
                if (blocked)
                    Print("VisionVwapEmaStrategy: account '" + acct + "' is not a Sim account and 'Allow live account' is off. No orders will be sent.");
            }
            else if (State == State.Terminated)
            {
                if (nTrades > 0)
                    Print(string.Format("VisionVwapEmaStrategy {0}: {1} trades, win {2:0}%, avg win {3:0.00}R, avg loss {4:0.00}R, total {5:+0.0;-0.0}R before commissions (see Strategy Analyzer for $ after commissions)",
                        Instrument != null ? Instrument.FullName : "", nTrades, 100.0 * nWins / nTrades,
                        nWins > 0 ? sumWinR / nWins : 0, nTrades > nWins ? sumLossR / (nTrades - nWins) : 0, rTotal));
            }
        }

        protected override void OnBarUpdate()
        {
            if (BarsInProgress == 1)
            {
                UpdateTrend();
                return;
            }
            if (BarsInProgress != 0)
                return;

            if (Bars.IsFirstBarOfSession)
            {
                pv = 0;
                vv = 0;
            }
            double src = (Open[0] + High[0] + Low[0] + Close[0]) / 4.0;
            pv += src * Volume[0];
            vv += Volume[0];
            vwap = vv > 0 ? pv / vv : Close[0];

            CountClosedTrades();
            if (CurrentBars[0] < Math.Max(BarsRequiredToTrade, AtrPeriod + 2) || blocked)
                return;

            DateTime et = TimeZoneInfo.ConvertTime(Time[0], Core.Globals.GeneralOptions.TimeZoneInfo, eastern);
            int barMinutes = BarsPeriod.BarsPeriodType == BarsPeriodType.Minute ? BarsPeriod.Value : 0;
            DateTime etStart = et.AddMinutes(-barMinutes);
            int hhmm = etStart.Hour * 100 + etStart.Minute;
            bool weekday = etStart.DayOfWeek != DayOfWeek.Saturday && etStart.DayOfWeek != DayOfWeek.Sunday;
            bool entryWindow = !UseSessionFilter || (weekday && hhmm >= EntryStartHHMM && hhmm <= EntryEndHHMM);
            bool flatNow = UseSessionFilter && (!weekday || hhmm >= FlatHHMM || hhmm < 930);
            if (etStart.Date != nyDay)
            {
                nyDay = etStart.Date;
                tradesToday = 0;
                rToday = 0;
            }

            int side = Math.Sign(ema[0] - vwap);
            bool cross = side != 0 && side != prevSide && !Bars.IsFirstBarOfSession;
            prevSide = side;

            // exits, decided at this close, filled at the next open
            if (Position.MarketPosition == MarketPosition.Long)
            {
                if (flatNow || Close[0] < vwap || (cross && side < 0))
                    ExitLong("VisionExitL", "VisionL");
                return;
            }
            if (Position.MarketPosition == MarketPosition.Short)
            {
                if (flatNow || Close[0] > vwap || (cross && side > 0))
                    ExitShort("VisionExitS", "VisionS");
                return;
            }

            // entries
            if (!cross || !entryWindow || flatNow || atr[0] <= 0)
                return;
            if (side < 0 && !AllowShorts)
                return;
            if (UseTrendFilter && !(side > 0 ? donLong == 1 : donShort == 1))
                return;
            if (tradesToday >= MaxTradesPerDay || rToday <= -DailyLossR)
                return;

            int ticks = (int)Math.Ceiling(StopAtr * atr[0] / TickSize);
            double riskPerContract = ticks * TickSize * Instrument.MasterInstrument.PointValue;
            int qty = Math.Min(MaxContracts, (int)Math.Floor(RiskDollars / riskPerContract));
            if (qty < 1 || ticks < 1)
                return;
            lastDist = ticks * TickSize;
            tradesToday++;
            if (side > 0)
            {
                SetStopLoss("VisionL", CalculationMode.Ticks, ticks, false);
                EnterLong(qty, "VisionL");
            }
            else
            {
                SetStopLoss("VisionS", CalculationMode.Ticks, ticks, false);
                EnterShort(qty, "VisionS");
            }
        }

        // R for each finished trade: from the trade's own entry and exit prices
        private void CountClosedTrades()
        {
            int n = SystemPerformance.AllTrades.Count;
            while (lastTradeCount < n)
            {
                Trade t = SystemPerformance.AllTrades[lastTradeCount];
                lastTradeCount++;
                if (lastDist <= 0)
                    continue;
                int dir = t.Entry.MarketPosition == MarketPosition.Long ? 1 : -1;
                double r = (t.Exit.Price - t.Entry.Price) * dir / lastDist;
                rToday += r;
                rTotal += r;
                nTrades++;
                if (r > 0) { nWins++; sumWinR += r; }
                else sumLossR += r;
            }
        }

        private void UpdateTrend()
        {
            int need = Math.Max(DonchianEntryDays, DonchianExitDays) + 1;
            if (CurrentBars[1] < need)
                return;
            double c = Closes[1][0];
            double hiIn = MAX(Highs[1], DonchianEntryDays)[1];
            double loIn = MIN(Lows[1], DonchianEntryDays)[1];
            double loOut = MIN(Lows[1], DonchianExitDays)[1];
            double hiOut = MAX(Highs[1], DonchianExitDays)[1];
            if (donLong == 0 && c > hiIn) donLong = 1;
            else if (donLong == 1 && c < loOut) donLong = 0;
            if (donShort == 0 && c < loIn) donShort = 1;
            else if (donShort == 1 && c > hiOut) donShort = 0;
        }

        #region Properties
        [NinjaScriptProperty]
        [Range(1, int.MaxValue)]
        [Display(Name = "EMA period", Order = 1, GroupName = "1. Signal")]
        public int EmaPeriod { get; set; }

        [NinjaScriptProperty]
        [Range(1, int.MaxValue)]
        [Display(Name = "ATR period", Order = 2, GroupName = "1. Signal")]
        public int AtrPeriod { get; set; }

        [NinjaScriptProperty]
        [Range(0.1, 10)]
        [Display(Name = "Stop = ATR x", Order = 3, GroupName = "1. Signal")]
        public double StopAtr { get; set; }

        [NinjaScriptProperty]
        [Range(1, double.MaxValue)]
        [Display(Name = "Risk per trade ($)", Order = 1, GroupName = "2. Risk")]
        public double RiskDollars { get; set; }

        [NinjaScriptProperty]
        [Range(1, int.MaxValue)]
        [Display(Name = "Max contracts", Order = 2, GroupName = "2. Risk")]
        public int MaxContracts { get; set; }

        [NinjaScriptProperty]
        [Range(1, int.MaxValue)]
        [Display(Name = "Max trades per day", Order = 3, GroupName = "2. Risk")]
        public int MaxTradesPerDay { get; set; }

        [NinjaScriptProperty]
        [Range(0.5, 20)]
        [Display(Name = "Stop for the day after -R", Order = 4, GroupName = "2. Risk")]
        public double DailyLossR { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Use daily trend filter", Order = 1, GroupName = "3. Filters")]
        public bool UseTrendFilter { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Allow shorts", Order = 8, GroupName = "3. Filters")]
        public bool AllowShorts { get; set; }

        [NinjaScriptProperty]
        [Range(2, 200)]
        [Display(Name = "Trend: breakout days", Order = 2, GroupName = "3. Filters")]
        public int DonchianEntryDays { get; set; }

        [NinjaScriptProperty]
        [Range(2, 200)]
        [Display(Name = "Trend: exit days", Order = 3, GroupName = "3. Filters")]
        public int DonchianExitDays { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Use New York session window", Order = 4, GroupName = "3. Filters")]
        public bool UseSessionFilter { get; set; }

        [NinjaScriptProperty]
        [Range(0, 2359)]
        [Display(Name = "First entry (HHMM, NY)", Order = 5, GroupName = "3. Filters")]
        public int EntryStartHHMM { get; set; }

        [NinjaScriptProperty]
        [Range(0, 2359)]
        [Display(Name = "Last entry (HHMM, NY)", Order = 6, GroupName = "3. Filters")]
        public int EntryEndHHMM { get; set; }

        [NinjaScriptProperty]
        [Range(0, 2359)]
        [Display(Name = "Be flat by (HHMM, NY)", Order = 7, GroupName = "3. Filters")]
        public int FlatHHMM { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Allow live account (leave OFF)", Order = 1, GroupName = "4. Safety")]
        public bool AllowLiveAccount { get; set; }
        #endregion
    }
}
