// VisionVwapEma: VWAP / EMA 9 day-trading plan, with alerts. INDICATOR ONLY: it never places orders.
//
// Alerts (NinjaTrader Alerts window + sound, and your phone if you set an ntfy topic):
//   GET READY  - EMA is closing in on VWAP and a signal in the trend direction may come soon.
//   BUY NOW / SHORT NOW - with contracts and stop ticks for your $ risk.
//   EXIT NOW   - candle closed back across VWAP, opposite cross, or 3:55 PM New York.
//   STOP HIT   - check you are flat.
//   Daily trend changed - which direction is allowed now.
//
// Rule (the version that held up best in the 2020-2026 BTC/ETH research):
//   1. Daily trend filter (Donchian 20/10): longs only after a daily close above the
//      20-day high (until a close below the 10-day low); shorts only after a daily close
//      below the 20-day low (until a close above the 10-day high).
//   2. Entry: a 5-min candle closes with EMA 9 crossing VWAP in the trend direction,
//      between 9:45 AM and 3:30 PM New York time. Enter at the next candle's open.
//   3. Stop: 1 x ATR(14) from entry. Size = your $ risk / stop.
//   4. No fixed target. Exit at the next open after a candle closes back across VWAP,
//      on an opposite cross, or at 3:55 PM New York time.
//   5. Max 3 trades a day; stop for the day after -2R.
//
// Install: NinjaTrader > New > NinjaScript Editor > Indicators > right-click > New Indicator,
// replace all text with this file, press F5 to compile. Or copy the file to
// Documents\NinjaTrader 8\bin\Custom\Indicators and compile from the editor.
#region Using declarations
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Media;
using System.Xml.Serialization;
using System.Threading.Tasks;
using NinjaTrader.Cbi;
using NinjaTrader.Data;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.NinjaScript;
using NinjaTrader.NinjaScript.DrawingTools;
#endregion

namespace NinjaTrader.NinjaScript.Indicators
{
    public class VisionVwapEma : Indicator
    {
        private double pv, vv, vwap;
        private int prevSide;
        private EMA ema;
        private ATR atr;
        private int donLong, donShort;
        private TimeZoneInfo eastern;

        // the virtual plan the indicator follows, so it can tell you when to exit
        private int pos;                 // 1 long, -1 short, 0 flat
        private double entry, stop, dist;
        private int pendingSide;
        private double pendingDist;
        private bool exitNext;
        private int tradesToday;
        private double rToday, rTotal;
        private int nTrades, nWins;
        private DateTime nyDay = DateTime.MinValue;
        private string lastPlan = "";
        private int headsUpSide;          // 1 = warned about a BUY, -1 = about a SHORT
        private int prevDonLong = -1, prevDonShort = -1;
        private string mkt = "";

        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description = "VWAP / EMA 9 day-trading plan with daily trend filter, ATR stop and position size. Never places orders.";
                Name = "VisionVwapEma";
                Calculate = Calculate.OnBarClose;
                IsOverlay = true;
                DisplayInDataBox = true;
                DrawOnPricePanel = true;
                PaintPriceMarkers = true;
                IsSuspendedWhileInactive = false;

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
                PlaySound = true;
                HeadsUpAtr = 0.3;
                PhoneTopic = "";

                AddPlot(new Stroke(Brushes.Orange, 2), PlotStyle.Line, "VWAP");
                AddPlot(new Stroke(Brushes.DeepSkyBlue, 2), PlotStyle.Line, "EMA");
                AddPlot(new Stroke(Brushes.Transparent, 1), PlotStyle.Line, "Signal"); // 1 long, -1 short, 0 none (for Market Analyzer)
            }
            else if (State == State.Configure)
            {
                AddDataSeries(BarsPeriodType.Day, 1);
            }
            else if (State == State.DataLoaded)
            {
                ema = EMA(BarsArray[0], EmaPeriod);
                atr = ATR(BarsArray[0], AtrPeriod);
                try { eastern = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"); }
                catch { eastern = TimeZoneInfo.Local; }
                mkt = Instrument != null ? Instrument.FullName : "";
                try { System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12; } catch { }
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

            // ---- session VWAP (OHLC4), resets at the start of each trading session
            if (Bars.IsFirstBarOfSession)
            {
                pv = 0;
                vv = 0;
            }
            double src = (Open[0] + High[0] + Low[0] + Close[0]) / 4.0;
            pv += src * Volume[0];
            vv += Volume[0];
            vwap = vv > 0 ? pv / vv : Close[0];
            Values[0][0] = vwap;
            Values[1][0] = ema[0];
            Values[2][0] = 0;

            if (CurrentBars[0] < AtrPeriod + 2)
                return;

            // ---- New York time of the bar's START (NinjaTrader stamps bars at their close)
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

            // ---- 1) orders decided at the previous close happen at this bar's open
            if (exitNext && pos != 0)
                CloseTrade(Open[0], "exit at open");
            exitNext = false;
            if (pendingSide != 0 && pos == 0)
            {
                pos = pendingSide;
                entry = Open[0];
                dist = pendingDist;
                stop = Instrument.MasterInstrument.RoundToTickSize(entry - dist * pos);
                tradesToday++;
                if (ChartControl != null)
                    Draw.HorizontalLine(this, "VisionStop", stop, Brushes.Red);
            }
            pendingSide = 0;

            // ---- 2) stop inside this bar
            if (pos != 0 && ((pos > 0 && Low[0] <= stop) || (pos < 0 && High[0] >= stop)))
            {
                string was = pos > 0 ? "LONG" : "SHORT";
                CloseTrade(stop, "STOP HIT");
                Say("Stop", Priority.High, "STOP HIT on " + mkt + " at " + Fmt(stop) + ". Your " + was + " should be closed by your stop order. Check that you are flat.");
            }

            // ---- 3) decisions at this close
            if (pos != 0)
            {
                string why = null;
                if (flatNow)
                    why = "end of day (3:55 PM NY)";
                else if (pos > 0 && Close[0] < vwap)
                    why = "candle closed below VWAP";
                else if (pos < 0 && Close[0] > vwap)
                    why = "candle closed above VWAP";
                if (why != null)
                {
                    exitNext = true;
                    Say("Exit", Priority.High, "EXIT NOW: close your " + mkt + " " + (pos > 0 ? "LONG" : "SHORT") + " right now. Reason: " + why + ".");
                }
            }

            int side = Math.Sign(ema[0] - vwap);
            bool cross = side != 0 && side != prevSide && !Bars.IsFirstBarOfSession;
            prevSide = side;

            if (cross && pos != 0 && side == -pos && !exitNext)
            {
                exitNext = true;
                Say("Exit", Priority.High, "EXIT NOW: close your " + mkt + " " + (pos > 0 ? "LONG" : "SHORT") + " right now. Reason: EMA crossed back the other way.");
            }

            if (cross && pos == 0 && entryWindow && !flatNow && atr[0] > 0)
            {
                bool trendOk = !UseTrendFilter || (side > 0 ? donLong == 1 : donShort == 1);
                if (side < 0 && !AllowShorts)
                    Note(side, "skipped: shorts are off");
                else if (!trendOk)
                    Note(side, "skipped: against the daily trend");
                else if (tradesToday >= MaxTradesPerDay)
                    Note(side, "skipped: " + MaxTradesPerDay + " trades already today");
                else if (rToday <= -DailyLossR)
                    Note(side, "skipped: daily loss limit hit");
                else
                    Plan(side);
            }
            if (cross)
                headsUpSide = 0;

            // ---- 4) heads-up: EMA is closing in on VWAP from the side that would give an allowed signal
            if (pos == 0 && pendingSide == 0 && !exitNext && atr[0] > 0 && !flatNow && CurrentBars[0] > 1)
            {
                int nowMin = etStart.Hour * 60 + etStart.Minute;
                int startMin = EntryStartHHMM / 100 * 60 + EntryStartHHMM % 100;
                int endMin = EntryEndHHMM / 100 * 60 + EntryEndHHMM % 100;
                bool soon = !UseSessionFilter || (weekday && nowMin >= startMin - 15 && nowMin <= endMin);
                double gap = ema[0] - vwap;
                double prevGap = ema[1] - Values[0][1];
                int wantSide = gap < 0 ? 1 : -1;     // EMA below VWAP: the next cross would be a BUY
                bool near = Math.Abs(gap) <= HeadsUpAtr * atr[0];
                bool closing = Math.Abs(gap) < Math.Abs(prevGap);
                bool allowed = (wantSide > 0
                        ? (!UseTrendFilter || donLong == 1)
                        : (AllowShorts && (!UseTrendFilter || donShort == 1)))
                    && tradesToday < MaxTradesPerDay && rToday > -DailyLossR;
                if (HeadsUpAtr > 0 && near && closing && allowed && soon && headsUpSide != wantSide)
                {
                    headsUpSide = wantSide;
                    string what = wantSide > 0 ? "BUY" : "SHORT";
                    if (ChartControl != null)
                        Draw.Diamond(this, "VisionReady" + CurrentBar, false, 0,
                            wantSide > 0 ? Low[0] - 6 * TickSize : High[0] + 6 * TickSize, Brushes.Gold);
                    Say("Ready", Priority.Medium, "GET READY: " + mkt + " may give a " + what
                        + " signal in the next few candles. Open the " + mkt + " chart and wait for " + what + " NOW.");
                }
                if (Math.Abs(gap) > 2 * HeadsUpAtr * atr[0])
                    headsUpSide = 0;
            }

            Values[2][0] = pos != 0 ? pos : pendingSide != 0 ? pendingSide : headsUpSide * 0.5;
            DrawPanel();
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
            if (prevDonLong >= 0 && (donLong != prevDonLong || donShort != prevDonShort))
            {
                string t = donLong == 1 ? "UP: only BUY signals on " + mkt + " now."
                    : donShort == 1 ? "DOWN: only SHORT signals on " + mkt + " now."
                    : "NONE: no signals on " + mkt + " until a new trend starts.";
                Say("Trend", Priority.Low, mkt + " daily trend changed to " + t);
            }
            prevDonLong = donLong;
            prevDonShort = donShort;
        }

        private void Plan(int side)
        {
            double d = StopAtr * atr[0];
            double pointValue = Instrument.MasterInstrument.PointValue;
            int ticks = (int)Math.Ceiling(d / TickSize);
            double riskPerContract = ticks * TickSize * pointValue;
            int qty = Math.Min(MaxContracts, (int)Math.Floor(RiskDollars / riskPerContract));
            double estStop = Instrument.MasterInstrument.RoundToTickSize(Close[0] - ticks * TickSize * side);
            pendingSide = side;
            pendingDist = ticks * TickSize;

            string dir = side > 0 ? "BUY (long)" : "SHORT (sell)";
            lastPlan = dir + " " + mkt
                + "\nEntry: market, at the next candle's open (about " + Fmt(Close[0]) + ")"
                + "\nStop loss: " + ticks + " ticks (about " + Fmt(estStop) + ")"
                + "\nContracts: " + (qty > 0 ? qty.ToString() : "0 - risk too small for 1 contract")
                + (qty > 0 ? "  (risk about $" + (qty * riskPerContract).ToString("0") + ")" : "")
                + "\nTarget: none. Exit when a 5-min candle closes back across VWAP."
                + "\nPlanned at " + Time[0].ToString("h:mm tt");
            if (ChartControl != null)
            {
                if (side > 0)
                    Draw.ArrowUp(this, "VisionSig" + CurrentBar, false, 0, Low[0] - 4 * TickSize, Brushes.LimeGreen);
                else
                    Draw.ArrowDown(this, "VisionSig" + CurrentBar, false, 0, High[0] + 4 * TickSize, Brushes.Red);
            }
            if (qty > 0)
                Say("Entry", Priority.High, (side > 0 ? "BUY NOW: " : "SHORT NOW: ") + mkt + " right now (market order). "
                    + qty + " contracts, stop " + ticks + " ticks (about " + Fmt(estStop) + "). No target: wait for my EXIT alert.");
            else
                Say("Entry", Priority.Medium, (side > 0 ? "BUY" : "SHORT") + " signal on " + mkt + ", but 1 contract risks more than $"
                    + RiskDollars.ToString("0") + ". Skip it, or raise 'Risk per trade'.");
        }

        private void Note(int side, string why)
        {
            if (ChartControl != null)
                Draw.Dot(this, "VisionSkip" + CurrentBar, false, 0, side > 0 ? Low[0] - 4 * TickSize : High[0] + 4 * TickSize, Brushes.Gray);
        }

        private void CloseTrade(double px, string why)
        {
            double r = (px - entry) * pos / dist;
            rToday += r;
            rTotal += r;
            nTrades++;
            if (r > 0) nWins++;
            pos = 0;
            if (ChartControl != null)
                RemoveDrawObject("VisionStop");
        }

        private void DrawPanel()
        {
            if (ChartControl == null)
                return;
            string trend = !UseTrendFilter ? "off"
                : donLong == 1 ? "UP (longs only)"
                : donShort == 1 ? "DOWN (shorts only)"
                : "NONE (no trades)";
            string now = pos > 0 ? "IN LONG from " + Fmt(entry) + ", stop " + Fmt(stop)
                : pos < 0 ? "IN SHORT from " + Fmt(entry) + ", stop " + Fmt(stop)
                : pendingSide != 0 ? (pendingSide > 0 ? "BUY NOW" : "SHORT NOW") + " at this candle's open"
                : headsUpSide != 0 ? "GET READY for a " + (headsUpSide > 0 ? "BUY" : "SHORT")
                : "flat, waiting";
            string txt = "VisionVwapEma (plan only, places no orders)"
                + "\nDaily trend: " + trend
                + "\nNow: " + now
                + "\nToday: " + tradesToday + " trades, " + rToday.ToString("+0.0;-0.0") + "R"
                + "\nOn this chart's history: " + nTrades + " trades, " + rTotal.ToString("+0.0;-0.0") + "R before fees"
                + (lastPlan.Length > 0 ? "\n\nLast plan:\n" + lastPlan : "");
            Draw.TextFixed(this, "VisionPanel", txt, TextPosition.TopRight);
        }

        private void Say(string id, Priority p, string msg)
        {
            if (State != State.Realtime)
                return;
            string sound = PlaySound ? NinjaTrader.Core.Globals.InstallDir + @"\sounds\Alert1.wav" : "";
            Brush back = id == "Entry" ? Brushes.DarkGreen : id == "Exit" || id == "Stop" ? Brushes.DarkRed : Brushes.Black;
            Alert("Vision" + id + CurrentBar, p, msg, sound, 10, back, Brushes.White);
            Print(Time[0] + " " + msg);
            string topic = (PhoneTopic ?? "").Trim();
            if (topic.Length > 0)
            {
                string title = "Vision " + mkt;
                string body = msg;
                Task.Run(() =>
                {
                    try
                    {
                        using (var wc = new System.Net.WebClient())
                        {
                            wc.Headers.Add("Title", title);
                            wc.UploadString("https://ntfy.sh/" + Uri.EscapeDataString(topic), body);
                        }
                    }
                    catch { }
                });
            }
        }

        private string Fmt(double price)
        {
            string t = TickSize.ToString(System.Globalization.CultureInfo.InvariantCulture);
            int dec = t.Contains(".") ? t.Length - t.IndexOf('.') - 1 : 0;
            return price.ToString("N" + dec);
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

        [Display(Name = "Play sound on alerts", Order = 1, GroupName = "4. Alerts")]
        public bool PlaySound { get; set; }

        [Range(0, 5)]
        [Display(Name = "GET READY when EMA is within (ATR)", Order = 2, GroupName = "4. Alerts", Description = "0 turns heads-up alerts off")]
        public double HeadsUpAtr { get; set; }

        [Display(Name = "Phone alerts: ntfy topic (blank = off)", Order = 3, GroupName = "4. Alerts")]
        public string PhoneTopic { get; set; }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> VwapLine { get { return Values[0]; } }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> EMALine { get { return Values[1]; } }

        [Browsable(false)]
        [XmlIgnore]
        public Series<double> Signal { get { return Values[2]; } }
        #endregion
    }
}
