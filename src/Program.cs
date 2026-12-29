// ============================================================================
// برنامج عبقرينو للتحليل الاستراتيجي والتشغيل والماليات (abkrino-strategy-ops-finance.exe v1.1.0)
// Built by ABKRINO (Eng. Mahmoud Mansour — AI & Automation Solutions Architect)
// Architecture: 100% Offline-First ("بدون كارت فكة") • Eco-Lite Native WPF (.NET 4.x)
// License: MIT Open-Source License • https://www.abkrino.app/store.html
// ============================================================================
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Printing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Xps;
using System.Windows.Xps.Packaging;

[assembly: ComVisible(false)]
[assembly: AssemblyTitle("برنامج عبقرينو للتحليل الاستراتيجي والتشغيل والماليات")]
[assembly: AssemblyDescription("ABKRINO Free Offline-First Desktop Suite (v1.1): 15 Consulting-Grade Financial, Operational & Strategic Calculators (CVP Break-Even, ROI/NPV, Cash-Flow Runway, TOWS/SWOT, PESTEL, Porter 5, RACI, EMV Risk).")]
[assembly: AssemblyCompany("ABKRINO")]
[assembly: AssemblyProduct("abkrino-strategy-ops-finance")]
[assembly: AssemblyCopyright("Copyright © 2026 ABKRINO — MIT License")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]

namespace AbkrinoFreeSuite
{
    public class FieldDef
    {
        public string Key;
        public string Label;
        public string Type;
        public string DefaultVal;
        public string Unit;
        public bool HasMin;
        public double MinVal;
        public bool HasMax;
        public double MaxVal;
        public string Hint;
        public FieldDef(string k, string l, string t, string d, string u, bool hMin, double minV, bool hMax, double maxV, string hint)
        {
            Key = k; Label = l; Type = t; DefaultVal = d; Unit = u;
            HasMin = hMin; MinVal = minV; HasMax = hMax; MaxVal = maxV; Hint = hint;
        }
    }

    public class ToolDef
    {
        public string Id;
        public string Badge;
        public string TitleAr;
        public string TitleEn;
        public string Methodology;
        public string HowToUse;
        public string WhenToUse;
        public string ExampleAr;
        public string CalcType;
        public FieldDef[] Fields;

        public ToolDef(string id, string badge, string titleAr, string titleEn, string meth, string how, string when, string ex, string calc, FieldDef[] fields)
        {
            Id = id; Badge = badge; TitleAr = titleAr; TitleEn = titleEn; Methodology = meth;
            HowToUse = how; WhenToUse = when; ExampleAr = ex; CalcType = calc; Fields = fields;
        }
    }

    public static class Palette
    {
        public static Brush Hex(string hex)
        {
            var b = (SolidColorBrush)(new BrushConverter().ConvertFromString(hex));
            b.Freeze();
            return b;
        }
        public static readonly Brush BgDeep = Hex("#06111A");
        public static readonly Brush BgSidebar = Hex("#081723");
        public static readonly Brush BgCard = Hex("#0C2030");
        public static readonly Brush BgCardElevated = Hex("#10293D");
        public static readonly Brush BgInput = Hex("#051018");
        public static readonly Brush BgReport = Hex("#071B28");
        public static readonly Brush BgTableHead = Hex("#0E2D42");
        public static readonly Brush BgTableAlt = Hex("#0A2233");
        public static readonly Brush BgRedSoft = Hex("#2B1115");
        public static readonly Brush BgGreenSoft = Hex("#0A2A22");
        public static readonly Brush BgBlueSoft = Hex("#0C253B");
        public static readonly Brush BorderSubtle = Hex("#1C384E");
        public static readonly Brush Accent = Hex("#10B981");
        public static readonly Brush AccentSoft = Hex("#0B2920");
        public static readonly Brush Teal = Hex("#2FD6BD");
        public static readonly Brush Green = Hex("#10B981");
        public static readonly Brush Sky = Hex("#38BDF8");
        public static readonly Brush Amber = Hex("#F4A340");
        public static readonly Brush Red = Hex("#EF4444");
        public static readonly Brush TextPrimary = Hex("#F1F7FB");
        public static readonly Brush TextSecondary = Hex("#9FB8C8");
        public static readonly Brush TextDark = Hex("#04131C");
    }


    public class KpiItem
    {
        public string Label;
        public string Value;
        public string Sub;
        public string Status; // "good", "warn", "bad", "info"
        public KpiItem(string l, string v, string s, string st) { Label = l; Value = v; Sub = s; Status = st; }
    }

    public class ValidationIssue
    {
        public string FieldKey;
        public string Message;
        public ValidationIssue(string k, string m) { FieldKey = k; Message = m; }
    }

    public class DiagnosticReport
    {
        public string RefCode;
        public string ToolTitleAr;
        public string Methodology;
        public string GeneratedAt;
        public int HealthScore;
        public string TierLevel; // "excellent", "good", "warning", "critical"
        public string HealthBadge;
        public string ExecSummary;
        public List<KpiItem> Kpis = new List<KpiItem>();
        public string TableTitle;
        public string[] TableHeaders = new string[0];
        public List<string[]> TableRows = new List<string[]>();
        public string RootDiagnosis;
        public List<string> RedFlags = new List<string>();
        public List<string> ActionSteps = new List<string>();
        public string PlainSummaryForAbkrino;
    }

    public static class InputValidator
    {
        public static string NormalizeDigits(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            var sb = new StringBuilder();
            foreach (char c in raw.Trim())
            {
                if (c >= '٠' && c <= '٩') sb.Append((char)('0' + (c - '٠')));
                else if (c >= '۰' && c <= '۹') sb.Append((char)('0' + (c - '۰')));
                else if (c == ',' || c == '٬' || c == '،') { /* strip thousand sep */ }
                else sb.Append(c);
            }
            return sb.ToString().Trim();
        }

        public static bool TryParseStrictNumber(string raw, out double val)
        {
            val = 0;
            string s = NormalizeDigits(raw).Replace(" ", "");
            if (s.EndsWith("%")) s = s.Substring(0, s.Length - 1).Trim();
            if (s.EndsWith("ج.م")) s = s.Substring(0, s.Length - 3).Trim();
            if (string.IsNullOrEmpty(s)) return false;
            if (!Regex.IsMatch(s, @"^[-+]?\d+(\.\d+)?$")) return false;
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out val) && !double.IsNaN(val) && !double.IsInfinity(val);
        }

        public static bool Validate(ToolDef tool, Dictionary<string, string> rawMap, out Dictionary<string, double> numVals, out Dictionary<string, string> strVals, out List<ValidationIssue> issues)
        {
            numVals = new Dictionary<string, double>();
            strVals = new Dictionary<string, string>();
            issues = new List<ValidationIssue>();

            foreach (var f in tool.Fields)
            {
                string raw = (rawMap != null && rawMap.ContainsKey(f.Key) && rawMap[f.Key] != null) ? rawMap[f.Key].Trim() : "";
                string shortLbl = Regex.Replace(f.Label, @"^\d+\.\s*", "");

                if (string.IsNullOrEmpty(raw))
                {
                    issues.Add(new ValidationIssue(f.Key, "الحقل «" + shortLbl + "» فارغ — فضلاً أدخل قيمة حقيقية من شغلك (أو اضغط تعبئة مثال للتجربة)."));
                    continue;
                }

                bool isNumericField = (f.Type == "currency" || f.Type == "number" || f.Type == "int" || f.Type == "percent" || f.Type == "score10" || f.Type == "score5");
                if (isNumericField)
                {
                    double v;
                    if (!TryParseStrictNumber(raw, out v))
                    {
                        issues.Add(new ValidationIssue(f.Key, "الحقل «" + shortLbl + "» يقبل أرقاماً صحيحة فقط (القيمة المدخلة \"" + raw + "\" ليست رقماً صالحاً)."));
                        continue;
                    }
                    if (f.Type == "int" && Math.Abs(v - Math.Round(v)) > 1e-6)
                    {
                        issues.Add(new ValidationIssue(f.Key, "الحقل «" + shortLbl + "» يجب أن يكون رقماً صحيحاً بدون كسور (مثل " + Math.Round(v) + ")."));
                        continue;
                    }
                    if (f.HasMin && v < f.MinVal)
                    {
                        issues.Add(new ValidationIssue(f.Key, "القيمة في «" + shortLbl + "» (" + v + ") أقل من الحد المسموح (" + f.MinVal + (string.IsNullOrEmpty(f.Unit) ? "" : " " + f.Unit) + ")."));
                        continue;
                    }
                    if (f.HasMax && v > f.MaxVal)
                    {
                        issues.Add(new ValidationIssue(f.Key, "القيمة في «" + shortLbl + "» (" + v + ") تتجاوز الحد الأقصى المنطقي (" + f.MaxVal.ToString("N0", CultureInfo.InvariantCulture) + (string.IsNullOrEmpty(f.Unit) ? "" : " " + f.Unit) + ")."));
                        continue;
                    }
                    numVals[f.Key] = v;
                    strVals[f.Key] = raw;
                }
                else
                {
                    string cleaned = Regex.Replace(raw, @"\s+", " ");
                    string lettersOnly = Regex.Replace(cleaned, @"[0-9٠-٩\s.,\-_/+*?!@#$%^&()]", "");
                    if (cleaned.Length < 3 || lettersOnly.Length < 2)
                    {
                        issues.Add(new ValidationIssue(f.Key, "الحقل «" + shortLbl + "» يحتاج وصفاً نصياً واضحاً (٣ حروف على الأقل وليس أرقاماً أو رموزاً فقط)."));
                        continue;
                    }
                    if (lettersOnly.Length >= 4 && new string(lettersOnly[0], lettersOnly.Length) == lettersOnly)
                    {
                        issues.Add(new ValidationIssue(f.Key, "النص المدخل في «" + shortLbl + "» غير واضح — اكتب وصفاً حقيقياً مختصراً لنشاطك."));
                        continue;
                    }
                    strVals[f.Key] = cleaned;
                }
            }

            if (issues.Count > 0) return false;

            // Cross-field business & accounting validation
            string ct = tool.CalcType;
            if (ct == "market_segmentation" && numVals["low_budget_egp"] >= numVals["vip_budget_egp"])
                issues.Add(new ValidationIssue("vip_budget_egp", "خطأ منطقي في التسعير: سعر باقة الـ VIP يجب أن يكون أعلى من سعر باقة البداية الاقتصادية."));
            else if (ct == "empathy_map" && numVals["offer_entry_egp"] >= numVals["core_offer_egp"])
                issues.Add(new ValidationIssue("offer_entry_egp", "خطأ منطقي: سعر خطوة البداية (المعاينة) يجب أن يكون أقل من سعر الباقة الأساسية الكاملة."));
            else if (ct == "unit_economics" && numVals["customers_won"] > numVals["leads_count"])
                issues.Add(new ValidationIssue("customers_won", "خطأ منطقي: عدد المشترين الفعليين لا يمكن أن يتجاوز إجمالي عدد الرسائل/العملاء المحتملين!"));
            else if (ct == "gap_analysis" && numVals["target_monthly_egp"] <= numVals["current_monthly_egp"])
                issues.Add(new ValidationIssue("target_monthly_egp", "الهدف الشهري المطلوب يجب أن يكون أعلى من صافي الدخل الحالي لحساب فجوة النمو."));
            else if (ct == "bcg" && numVals["dead_stock_egp"] > numVals["total_inventory_egp"])
                issues.Add(new ValidationIssue("dead_stock_egp", "خطأ محاسبي: قيمة البضاعة الراكدة لا يمكن أن تتجاوز إجمالي قيمة المخزون الكلي!"));
            else if (ct == "fishbone" && numVals["monthly_leak_egp"] > numVals["monthly_revenue_egp"] * 1.5)
                issues.Add(new ValidationIssue("monthly_leak_egp", "قيمة التسريب الشهري تتجاوز 150% من إجمالي المبيعات الشهرية — راجع الرقمين بالجنيه."));
            else if (ct == "pestel" && numVals["monthly_cogs_egp"] > numVals["monthly_rev_egp"] * 1.5)
                issues.Add(new ValidationIssue("monthly_cogs_egp", "تكلفة الخامات الشهرية قبل الزيادة أعلى بكثير من المبيعات — تأكد من إدخال أرقام الشهر الواحد."));

            return issues.Count == 0;
        }
    }

    public static class ReportCalculator
    {
        public static string Fmt(double n) { return Math.Round(n).ToString("N0", CultureInfo.InvariantCulture); }
        public static string Fmt1(double n) { return n.ToString("0.0", CultureInfo.InvariantCulture); }
        public static string Fmt2(double n) { return n.ToString("0.00", CultureInfo.InvariantCulture); }
        public static int Clamp(double v, int lo, int hi) { int r = (int)Math.Round(v); return r < lo ? lo : (r > hi ? hi : r); }

        public static DiagnosticReport Compute(ToolDef tool, Dictionary<string, double> num, Dictionary<string, string> txt)
        {
            var r = new DiagnosticReport();
            r.ToolTitleAr = tool.TitleAr;
            r.Methodology = tool.Methodology;
            var now = DateTime.Now;
            r.GeneratedAt = now.ToString("yyyy-MM-dd HH:mm");
            string prefix = tool.CalcType.Length >= 4 ? tool.CalcType.Substring(0, 4).ToUpperInvariant() : tool.CalcType.ToUpperInvariant();
            r.RefCode = "ABK-" + prefix + "-" + now.ToString("MMdd") + "-" + (100 + ((now.Minute * 7 + now.Second) % 899));
            string ct = tool.CalcType;

            if (ct == "fishbone")
            {
                double rev = num["monthly_revenue_egp"], leak = num["monthly_leak_egp"];
                double leakPct = (leak / rev) * 100.0, yr = leak * 12.0, rec75 = yr * 0.75, rec90 = yr * 0.90;
                r.HealthScore = Clamp(92 - leakPct * 4.2, 15, 92);
                r.HealthBadge = leakPct >= 8 ? "نزيف تشغيلي حاد يتآكل معه صافي الربح" : (leakPct >= 3.5 ? "تسريب متوسط قابل للاسترداد السريع" : "هدر محدود تحت السيطرة");
                r.ExecSummary = "يرصد تحليل عظمة السمكة (Ishikawa 5M) لمشكلة «" + txt["problem"] + "» تسريباً تشغيلياً يلتهم " + Fmt1(leakPct) + "% من المبيعات الشهرية (" + Fmt(yr) + " ج.م سنوياً كتكلفة جودة رديئة COPQ). ضبط حلقة الرقابة يسترد ما بين " + Fmt(rec75) + " و" + Fmt(rec90) + " ج.م سنوياً.";
                r.Kpis.Add(new KpiItem("النزيف الشهري المرصود", Fmt(leak) + " ج.م", Fmt1(leakPct) + "% من المبيعات (المعيار الآمن ≤ 2%)", leakPct > 4 ? "bad" : "warn"));
                r.Kpis.Add(new KpiItem("التكلفة السنوية المتراكمة (COPQ)", Fmt(yr) + " ج.م", "خسارة تخصم مباشرة من صافي ربح المالك", "bad"));
                r.Kpis.Add(new KpiItem("الوفر السنوي الواقعي (استرداد 75%)", "+" + Fmt(rec75) + " ج.م", "يعادل +" + Fmt(rec75 / 12.0) + " ج.م سيولة إضافية/شهر", "good"));
                r.Kpis.Add(new KpiItem("سقف الاستثمار المجدي للعلاج", Fmt(leak * 2.5) + " ج.م", "يسترد تكلفته في أقل من 75 يوم تشغيل", "info"));
                r.TableTitle = "مصفوفة تفكيك الجذور الخمسة (Ishikawa 5M) وتوزيع أثر التسريب";
                r.TableHeaders = new[] { "محور الجذر (5M)", "الخلل المرصود في نشاطك", "حصة الأثر", "التكلفة السنوية", "الضابط الوقائي الحاسم" };
                r.TableRows.Add(new[] { "1. الأفراد (Manpower)", txt["people_cause"], "35%", Fmt(yr * 0.35) + " ج.م", "إلغاء الصرف الشفهي وربط كل حركة باسم مستخدم" });
                r.TableRows.Add(new[] { "2. الإجراءات والقياس (Method)", txt["process_cause"], "40%", Fmt(yr * 0.40) + " ج.م", "مطابقة يومية لحظية بين الدفتري والفعلي" });
                r.TableRows.Add(new[] { "3. الخامات والمعدات (Material)", txt["material_cause"], "25%", Fmt(yr * 0.25) + " ج.م", "معيار فحص استلام خامة وصيانة وقائية" });
                r.TableRows.Add(new[] { "الإجمالي / هدف الاسترداد (80%)", txt["problem"], "100%", Fmt(yr) + " ج.م", "استرداد +" + Fmt(yr * 0.80) + " ج.م سنوياً للخزنة" });
                r.RootDiagnosis = "الخلل الجذري ليس في ضعف المبيعات (" + Fmt(rev) + " ج.م/شهر)، بل في انفصال التنفيذ البشري («" + txt["people_cause"] + "») عن الرقابة اللحظية («" + txt["process_cause"] + "») مع ضغط («" + txt["material_cause"] + "»).";
                if (leakPct > 5) r.RedFlags.Add("خطر تآكل الهامش: نسبة التسريب (" + Fmt1(leakPct) + "%) تتجاوز السقف الآمن (2%) بأكثر من الضعف.");
                r.RedFlags.Add("تأجيل الحل شهراً واحداً إضافياً يكلف الخزنة خسارة مؤكدة قدرها " + Fmt(leak) + " ج.م (" + Fmt(leak / 26.0) + " ج.م كل يوم عمل).");
                r.ActionSteps.Add("خلال 48 ساعة (إيقاف النزيف اليدوي): منع أي حركة صرف أو تسليم بدون إذن موحّد يعالج «" + txt["people_cause"] + "» لوقف أول 30% من الهدر (~" + Fmt(leak * 0.3) + " ج.م/شهر).");
                r.ActionSteps.Add("خلال 14 يوماً (سد نقطة العمى): تفعيل جرد ومطابقة يومية سريعة تعالج «" + txt["process_cause"] + "» وفحص «" + txt["material_cause"] + "» بعينة قياسية.");
                r.ActionSteps.Add("خلال 30 يوماً (الأتمتة المستدامة): ربط المخزن والتشغيل والفواتير بنظام أوفلاين يخفض الهدر تحت 1.5% ويسترد +" + Fmt(rec75) + " ج.م سنوياً.");
            }
            else if (ct == "brainstorming")
            {
                double hrsDay = num["hours_day"], daysWk = num["days_week"], target = num["target_income_egp"];
                double moHours = hrsDay * daysWk * 4.33, billable = moHours * 0.65;
                double effHr = target / Math.Max(1.0, billable);
                double pQuick = Math.Max(300, Math.Round((effHr * 2.5) / 50.0) * 50.0);
                double pCore = Math.Max(1000, Math.Round((effHr * 7.5) / 100.0) * 100.0);
                double pRet = Math.Max(1500, Math.Round((effHr * 6.0) / 100.0) * 100.0);
                int nQuick = Math.Max(2, (int)Math.Round((target * 0.20) / pQuick));
                int nCore = Math.Max(1, (int)Math.Round((target * 0.45) / pCore));
                int nRet = Math.Max(1, (int)Math.Ceiling(Math.Max(pRet, target - (nQuick * pQuick + nCore * pCore)) / pRet));
                double projTot = nQuick * pQuick + nCore * pCore + nRet * pRet;
                double hrsNeed = nQuick * 2.5 + nCore * 7.5 + nRet * 6.0;
                double loadPct = (hrsNeed / Math.Max(1.0, moHours)) * 100.0;
                r.HealthScore = Clamp(loadPct <= 75 ? 86 : (loadPct <= 100 ? 68 : 42), 25, 94);
                r.HealthBadge = loadPct <= 80 ? "خطة دخل واقعية ومستدامة زمنياً" : "هدف مرتفع يتطلب رفع التسعير أو قوالب جاهزة";
                r.ExecSummary = "بناءً على إتاحة " + Fmt(moHours) + " ساعة شهرياً واستهداف " + Fmt(target) + " ج.م من خبرتك في «" + txt["skill"] + "»، فإن القيمة الصافية لساعة عملك هي " + Fmt(effHr) + " ج.م/ساعة. المحفظة المهندسة أدناه تحقق " + Fmt(projTot) + " ج.م/شهرياً باستهلاك " + Fmt(loadPct) + "% من وقتك.";
                r.Kpis.Add(new KpiItem("الطاقة الزمنية الشهرية", Fmt(moHours) + " ساعة", "منها ~" + Fmt(billable) + " ساعة قابلة للفوترة المباشرة (65%)", "info"));
                r.Kpis.Add(new KpiItem("قيمة ساعة العمل المستهدفة", Fmt(effHr) + " ج.م/ساعة", "شاملة هامش وقت التسويق والمتابعة", effHr <= 1200 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("إيراد محفظة الباقات المحسوب", Fmt(projTot) + " ج.م/شهر", "يغطي " + Fmt((projTot / target) * 100) + "% من الهدف", "good"));
                r.Kpis.Add(new KpiItem("معدل استهلاك وقتك الفعلي", Fmt(loadPct) + "%", "المعيار الصحي المستدام ≤ 75%", loadPct <= 80 ? "good" : "warn"));
                r.TableTitle = "مصفوفة مسارات الدخل الـ 3 المهندسة من خبرتك";
                r.TableHeaders = new[] { "مسار الدخل المقترح", "طبيعة التسليم للعميل", "السعر المقترح", "العدد الشهري", "الإيراد الشهري" };
                r.TableRows.Add(new[] { "1. خدمة تشخيص سريعة (Entry Audit)", "جلسة فحص وتقرير عملي لـ " + txt["audience"], Fmt(pQuick) + " ج.م", nQuick + " عميل", Fmt(nQuick * pQuick) + " ج.م" });
                r.TableRows.Add(new[] { "2. باقة تأسيس وتطبيق (Core Package)", "تنفيذ الحل الأساسي في " + txt["skill"], Fmt(pCore) + " ج.م", nCore + " عميل", Fmt(nCore * pCore) + " ج.م" });
                r.TableRows.Add(new[] { "3. عقد متابعة شهري (Retainer)", "مراجعة شهرية ودعم مستمر يثبت التدفق", Fmt(pRet) + " ج.م", nRet + " عقد", Fmt(nRet * pRet) + " ج.م" });
                r.TableRows.Add(new[] { "الإجمالي الشهري المحسوب", "وقت التسليم: " + Fmt1(hrsNeed) + " ساعة/شهر", "—", (nQuick + nCore + nRet) + " تعامل", Fmt(projTot) + " ج.م" });
                r.RootDiagnosis = "تقسيم عرضك لشريحة (" + txt["audience"] + ") إلى تشخيص منخفض المخاطرة بـ " + Fmt(pQuick) + " ج.م يفتح الباب سريعاً ويرقّي العميل تلقائياً لباقة الـ " + Fmt(pCore) + " ج.م وعقد المتابعة بـ " + Fmt(pRet) + " ج.م.";
                if (effHr > 1000) r.RedFlags.Add("تنبيه تسعيري: هدف الدخل يتطلب سعر ساعة مرتفع (" + Fmt(effHr) + " ج.م) — استخدم قوالب وأدوات جاهزة لتقليص ساعات التنفيذ.");
                r.ActionSteps.Add("خلال 48 ساعة: جهّز عرض تشخيص عملي من صفحة واحدة لـ (" + txt["audience"] + ") بسعر دخول " + Fmt(pQuick) + " ج.م.");
                r.ActionSteps.Add("خلال 14 يوماً: تواصل مع " + Math.Max(15, nQuick * 5) + " عميل محتمل لإغلاق أول " + nQuick + " جلسات تشخيص وترقية " + Math.Max(1, nCore) + " للباقة الكاملة.");
                r.ActionSteps.Add("خلال 30 يوماً: حوّل العملاء المنجزين لعقد متابعة شهري بـ " + Fmt(pRet) + " ج.م لتثبيت " + Fmt(nRet * pRet) + " ج.م إيراد شهري متكرر.");
            }
            else if (ct == "mind_mapping")
            {
                double goal = num["orders_goal_30d"], aov = num["avg_order_value_egp"], team = num["team_count"], hrs = num["work_hours_day"];
                double revGoal = goal * aov, dailyOrd = goal / 26.0, wkHrs = team * hrs * 6.0;
                double minsPerOrd = (team * hrs * 26.0 * 60.0) / Math.Max(1.0, goal);
                r.HealthScore = Clamp(minsPerOrd >= 45 ? 84 : (minsPerOrd >= 20 ? 67 : 44), 25, 92);
                r.HealthBadge = minsPerOrd >= 30 ? "سعة الفريق كافية بشرط حل عنق الزجاجة" : "ضغط تشغيلي مرتفع على الفريق يتطلب أتمتة فورية";
                r.ExecSummary = "لتحقيق " + Fmt(goal) + " طلب خلال 30 يوماً بإجمالي " + Fmt(revGoal) + " ج.م في «" + txt["project_name"] + "»، يحتاج الفريق (" + Fmt(team) + " فرد) لإغلاق " + Fmt1(dailyOrd) + " طلب يومياً بتوزيع " + Fmt(wkHrs) + " ساعة عمل أسبوعياً على 4 محاور متوازنة.";
                r.Kpis.Add(new KpiItem("إجمالي المبيعات المستهدفة (30 يوم)", Fmt(revGoal) + " ج.م", Fmt(goal) + " طلب × " + Fmt(aov) + " ج.م", "good"));
                r.Kpis.Add(new KpiItem("معدل الإنجاز اليومي المطلوب", Fmt1(dailyOrd) + " طلب/يوم", Fmt1(dailyOrd / team) + " طلب لكل فرد يومياً", "info"));
                r.Kpis.Add(new KpiItem("طاقة العمل الأسبوعية للفريق", Fmt(wkHrs) + " ساعة/أسبوع", Fmt(team) + " أفراد × " + hrs + " ساعات × 6 أيام", "info"));
                r.Kpis.Add(new KpiItem("نصيب الطلب من وقت الفريق الكلي", Fmt(minsPerOrd) + " دقيقة/طلب", "شامل التسويق والرد والتجهيز والتحصيل", minsPerOrd >= 30 ? "good" : "warn"));
                r.TableTitle = "مصفوفة تفكيك الخريطة الذهنية وتوزيع ساعات الفريق الأسبوعية";
                r.TableHeaders = new[] { "فرع الخريطة الذهنية", "وزن الوقت", "الساعات الأسبوعية", "المخرج الرقمي (KPI)", "الإجراء الحاسم" };
                r.TableRows.Add(new[] { "1. إصلاح عنق الزجاجة والعمليات", "35%", Fmt1(wkHrs * 0.35) + " ساعة", "صفر تأخير في المخزن والرد", "علاج جذري لـ: " + txt["biggest_chaos"] });
                r.TableRows.Add(new[] { "2. التسويق وجلب الطلبات", "30%", Fmt1(wkHrs * 0.30) + " ساعة", Math.Ceiling(dailyOrd * 4) + " استفسار مؤهل/يوم", "تثبيت عرض واضح وسعر مباشر" });
                r.TableRows.Add(new[] { "3. المبيعات وتأكيد الطلبات", "20%", Fmt1(wkHrs * 0.20) + " ساعة", Fmt1(dailyOrd) + " طلب مؤكد/يوم", "رد ومتابعة في أقل من 5 دقائق" });
                r.TableRows.Add(new[] { "4. التسليم والتحصيل النقدي", "15%", Fmt1(wkHrs * 0.15) + " ساعة", Fmt(revGoal / 4.0) + " ج.م/أسبوع", "مطابقة يومية للتحصيل والمرتجع" });
                r.RootDiagnosis = "التشتت في «" + txt["project_name"] + "» ناتج عن تداخل الفروع الأربعة مع بقاء «" + txt["biggest_chaos"] + "» بلا نظام قياسي يضبط إيقاع الـ " + Fmt(team) + " أفراد.";
                if (minsPerOrd < 25) r.RedFlags.Add("اختناق طاقة بشرية: الوقت المتاح للطلب (" + Fmt(minsPerOrd) + " دقيقة) ضيق جداً — أتمتة الرد وتأكيد الأوردر إلزامية.");
                r.ActionSteps.Add("خلال 48 ساعة: خصّص " + Fmt(wkHrs * 0.35) + " ساعة هذا الأسبوع لإنهاء بؤرة الفوضى «" + txt["biggest_chaos"] + "» بإجراء موحد.");
                r.ActionSteps.Add("خلال 14 يوماً: ألزم الفريق بمراجعة يومية مسائية من 3 أرقام فقط: (الاستفسارات • " + Fmt1(dailyOrd) + " طلب مؤكد • الكاش المحصّل).");
                r.ActionSteps.Add("خلال 30 يوماً: راجع التقدم كل سبت لإغلاق هدف الـ " + Fmt(revGoal) + " ج.م بدون تراكم متأخرات.");
            }
            else if (ct == "scamper")
            {
                double aov = num["avg_price"], ords = num["monthly_orders"], gm = num["gross_margin_pct"] / 100.0;
                double curRev = aov * ords, curGp = curRev * gm;
                double bundleP = Math.Round((aov * 1.35) / 10.0) * 10.0, blendAov = aov * 1.18, newOrds = Math.Round(ords * 1.15);
                double newRev = blendAov * newOrds, newGp = newRev * Math.Min(0.95, gm + 0.03), lift = newGp - curGp;
                r.HealthScore = Clamp(64 + gm * 35, 40, 93);
                r.HealthBadge = "رافعة ربح صافية +" + Fmt(lift) + " ج.م/شهرياً بدون رأس مال جديد";
                r.ExecSummary = "بتطبيق عدسات SCAMPER على «" + txt["current_offer"] + "» (مجمل ربح حالي " + Fmt(curGp) + " ج.م/شهر)، فإن طرح باقة «" + txt["bundle_idea"] + "» وإلغاء عائق «" + txt["customer_complaint"] + "» يرفع مجمل الربح الشهري بمقدار +" + Fmt(lift) + " ج.م (+" + Fmt(lift * 12) + " ج.م سنوياً).";
                r.Kpis.Add(new KpiItem("مجمل الربح الشهري الحالي", Fmt(curGp) + " ج.م", "من مبيعات " + Fmt(curRev) + " ج.م (" + Fmt(ords) + " فاتورة)", "info"));
                r.Kpis.Add(new KpiItem("سعر الباقة المدمجة المقترح", Fmt(bundleP) + " ج.م", "+35% قيمة مجمعة أعلى من البيعة الفردية", "good"));
                r.Kpis.Add(new KpiItem("الزيادة الشهرية في مجمل الربح", "+" + Fmt(lift) + " ج.م/شهر", "يرتفع مجمل الربح إلى " + Fmt(newGp) + " ج.م", "good"));
                r.Kpis.Add(new KpiItem("العائد السنوي للابتكار التسعيري", "+" + Fmt(lift * 12) + " ج.م/سنة", "بنفس إيجار وترافيك النشاط الحالي", "good"));
                r.TableTitle = "مصفوفة عدسات SCAMPER ومقارنة الأثر المالي الشهري";
                r.TableHeaders = new[] { "السيناريو / العدسة", "التطبيق العملي", "متوسط الفاتورة", "عدد البيعات", "مجمل الربح الشهري" };
                r.TableRows.Add(new[] { "1. الوضع الحالي (بيع فردي)", txt["current_offer"], Fmt(aov) + " ج.م", Fmt(ords), Fmt(curGp) + " ج.م" });
                r.TableRows.Add(new[] { "2. عدسة الحذف (Eliminate)", "إلغاء شكوى: " + txt["customer_complaint"], Fmt(aov) + " ج.م", Fmt(newOrds) + " (+15%)", Fmt(aov * newOrds * gm) + " ج.م" });
                r.TableRows.Add(new[] { "3. عدسة الدمج (Combine)", txt["bundle_idea"], Fmt(blendAov) + " ج.م", Fmt(ords), Fmt(blendAov * ords * Math.Min(0.95, gm + 0.03)) + " ج.م" });
                r.TableRows.Add(new[] { "4. الدمج + الحذف معاً (المستهدف)", "باقة جاهزة واضحة السعر والضمان", Fmt(blendAov) + " ج.م", Fmt(newOrds), Fmt(newGp) + " ج.م (+" + Fmt(lift) + ")" });
                r.RootDiagnosis = "علاج شكوى «" + txt["customer_complaint"] + "» يزيل فرملة الشراء، وتقديم باقة «" + txt["bundle_idea"] + "» بـ " + Fmt(bundleP) + " ج.م يرفع متوسط الفاتورة فوراً دون تكلفة إعلانات إضافية.";
                if (num["gross_margin_pct"] < 20) r.RedFlags.Add("هامش الربح الحالي منخفض (" + num["gross_margin_pct"] + "%): اجعل الصنف المكمل في الباقة عالي الهامش ولا تحرق السعر.");
                r.ActionSteps.Add("خلال 48 ساعة: جهّز عرض «" + txt["bundle_idea"] + "» بسعر " + Fmt(bundleP) + " ج.م كخيار أول أمام كل عميل.");
                r.ActionSteps.Add("خلال 14 يوماً: أزل عائق «" + txt["customer_complaint"] + "» من رحلة الشراء لرفع الفواتير من " + Fmt(ords) + " إلى " + Fmt(newOrds) + ".");
                r.ActionSteps.Add("خلال 30 يوماً: قِس اختيار الباقة المدمجة (الهدف ≥ 40% من المشترين لتحقيق +" + Fmt(lift) + " ج.م/شهر).");
            }
            else if (ct == "design_thinking")
            {
                double painMo = num["pain_cost_monthly_egp"], painYr = painMo * 12.0, price = num["willing_pay_egp"], build = num["mvp_build_cost_egp"];
                double valRatio = painYr / Math.Max(1.0, price);
                int beClients = build > 0 ? (int)Math.Ceiling(build / price) : 1;
                double net50 = (price * 50.0) - build;
                r.HealthScore = Clamp(valRatio >= 5 ? 88 : (valRatio >= 2.5 ? 74 : (valRatio >= 1.2 ? 52 : 28)), 18, 95);
                r.HealthBadge = valRatio >= 4 ? "جدوى قوية جداً — العميل يكسب " + Fmt1(valRatio) + "x ما يدفعه" : (valRatio >= 1.5 ? "جدوى مقبولة تحتاج إبراز الوفر المالي" : "تحذير: السعر قريب جداً من تكلفة المشكلة عند العميل!");
                r.ExecSummary = "المشكلة «" + txt["daily_pain"] + "» تكلف شريحة (" + txt["user_group"] + ") نحو " + Fmt(painYr) + " ج.م سنوياً، مقابل تسعيرك البالغ " + Fmt(price) + " ج.م (معامل قيمة للسعر " + Fmt1(valRatio) + "x). تغطية تكلفة بناء الـ MVP (" + Fmt(build) + " ج.م) تتحقق من أول " + beClients + " عملاء فقط.";
                r.Kpis.Add(new KpiItem("تكلفة المشكلة على العميل سنوياً", Fmt(painYr) + " ج.م/سنة", Fmt(painMo) + " ج.م خسارة شهرية متكررة", "info"));
                r.Kpis.Add(new KpiItem("معامل القيمة مقابل السعر للعميل", Fmt1(valRatio) + "x", "المعيار العالمي للإقناع السريع ≥ 3.0x", valRatio >= 3 ? "good" : (valRatio >= 1.5 ? "warn" : "bad")));
                r.Kpis.Add(new KpiItem("نقطة تعادل تطوير الـ MVP", beClients + " عميل فقط", "لاسترداد تكلفة التجهيز (" + Fmt(build) + " ج.م)", beClients <= 15 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("صافي ربح أول 50 عميل", (net50 >= 0 ? "+" : "") + Fmt(net50) + " ج.م", "إجمالي مبيعات " + Fmt(price * 50) + " ج.م", net50 > 0 ? "good" : "bad"));
                r.TableTitle = "جدول التحقق المالي ومراحل إطلاق النموذج الأولي (MVP)";
                r.TableHeaders = new[] { "مرحلة الإطلاق", "عدد العملاء", "إجمالي الإيراد", "صافي الربح بعد تكلفة البناء", "هدف التحقق" };
                r.TableRows.Add(new[] { "1. دفعة التعادل", beClients + " عميل", Fmt(beClients * price) + " ج.م", Fmt(beClients * price - build) + " ج.م", "استرداد 100% من تكلفة بناء الـ MVP" });
                r.TableRows.Add(new[] { "2. دفعة الإثبات (Pilot)", "10 عملاء", Fmt(10 * price) + " ج.م", Fmt(10 * price - build) + " ج.م", "توثيق 5 قصص نجاح حقيقية بالأرقام" });
                r.TableRows.Add(new[] { "3. التوسع الأولي", "50 عميلاً", Fmt(50 * price) + " ج.م", "+" + Fmt(net50) + " ج.م", "السيطرة على شريحة " + txt["user_group"] });
                r.RootDiagnosis = valRatio < 1.5 ? "سعر الحل (" + Fmt(price) + " ج.م) مرتفع مقارنة بتكلفة المشكلة السنوية (" + Fmt(painYr) + " ج.م) — خفض سعر الدخول أو استهدف عميلاً حجم نزيفه أكبر." : "العميل يسترد ما دفعه (" + Fmt(price) + " ج.م) خلال " + Math.Max(1, (int)Math.Round((price / painMo) * 30)) + " يوماً من وقف نزيف «" + txt["daily_pain"] + "».";
                if (valRatio < 2) r.RedFlags.Add("معامل القيمة للسعر (" + Fmt1(valRatio) + "x) أقل من 3x — العميل يحتاج رؤية وفر مالي واضح أضعاف السعر.");
                r.ActionSteps.Add("خلال 48 ساعة: اعرض نموذج «" + txt["prototype_goal"] + "» على 10 من (" + txt["user_group"] + ") وتحقق من نزيف الـ " + Fmt(painMo) + " ج.م/شهر.");
                r.ActionSteps.Add("خلال 14 يوماً: حصّل حجزاً مبكراً من أول " + Math.Min(5, beClients) + " عملاء قبل صرف كامل ميزانية الـ " + Fmt(build) + " ج.م.");
                r.ActionSteps.Add("خلال 30 يوماً: أطلق النسخة المركزة وأكمل أول " + beClients + " عميلاً لتغطية التكلفة بالكامل.");
            }
            else if (ct == "user_persona")
            {
                double ticket = num["ticket_egp"], goalB = num["monthly_buyers_goal"], closePct = num["current_close_pct"];
                double trgRev = ticket * goalB;
                int leadsNeed = (int)Math.Ceiling(goalB / (closePct / 100.0));
                double newClose = Math.Min(65.0, Math.Round(closePct * 1.45, 1));
                int newBuyers = (int)Math.Round(leadsNeed * (newClose / 100.0));
                double newRev = newBuyers * ticket;
                r.HealthScore = Clamp(52 + Math.Min(38, closePct * 2.2), 35, 93);
                r.HealthBadge = closePct >= 12 ? "معدل إغلاق قوي لشخصية عميل محددة" : "فرصة مضاعفة الإغلاق بمعالجة هاجس الثقة في أول رسالة";
                r.ExecSummary = "لتحقيق " + Fmt(goalB) + " بيعة شهرياً في «" + txt["business_type"] + "» بإجمالي " + Fmt(trgRev) + " ج.م عند إغلاق " + closePct + "%، تحتاج إلى " + Fmt(leadsNeed) + " مستفسر مؤهل شهرياً (" + Fmt1(leadsNeed / 26.0) + " يومياً). إبراز دليل الثقة «" + txt["trust_trigger"] + "» يرفع الإغلاق إلى " + Fmt1(newClose) + "% ويحقق " + Fmt(newRev) + " ج.م.";
                r.Kpis.Add(new KpiItem("إيراد الشريحة المستهدف شهرياً", Fmt(trgRev) + " ج.م", Fmt(goalB) + " مشتري × " + Fmt(ticket) + " ج.م", "good"));
                r.Kpis.Add(new KpiItem("الاستفسارات المؤهلة المطلوبة", Fmt(leadsNeed) + " مستفسر/شهر", Fmt1(leadsNeed / 26.0) + " استفسار/يوم عند إغلاق " + closePct + "%", "info"));
                r.Kpis.Add(new KpiItem("الإغلاق المتوقع مع دليل الثقة", Fmt1(newClose) + "%", "بدلاً من " + closePct + "% حالياً (+45% كفاءة)", "good"));
                r.Kpis.Add(new KpiItem("مبيعات إضافية من نفس الترافيك", "+" + Fmt(newRev - trgRev) + " ج.م/شهر", "إغلاق " + newBuyers + " مشتري بدل " + Fmt(goalB), "good"));
                r.TableTitle = "مصفوفة الهندسة البيعية لشخصية المشتري (Buyer Persona)";
                r.TableHeaders = new[] { "البُعد السلوكي", "توصيف شريحتك", "الترجمة في الإعلان والبيع", "الأثر المستهدف" };
                r.TableRows.Add(new[] { "1. الهوية والدافع", txt["persona_profile"], "مخاطبة العميل بلغته في أول سطرين", "جذب " + Fmt(leadsNeed) + " استفسار مطابق" });
                r.TableRows.Add(new[] { "2. الخوف الأكبر (Fear)", txt["buyer_fear"], "تسمية الخوف والرد عليه قبل أن يسأل", "منع انسحاب العميل بعد السعر" });
                r.TableRows.Add(new[] { "3. مفتاح الثقة (Proof)", txt["trust_trigger"], "إبراز الدليل البصري والضمان فوراً", "رفع الإغلاق إلى " + Fmt1(newClose) + "%" });
                r.TableRows.Add(new[] { "4. المحصلة المالية", "متوسط صفقة " + Fmt(ticket) + " ج.م", "متابعة المترددين بعد 24 و72 ساعة", Fmt(newRev) + " ج.م مبيعات/شهر" });
                r.RootDiagnosis = "شريحة (" + txt["persona_profile"] + ") لا ترفض صفقة الـ " + Fmt(ticket) + " ج.م للسعر وحده، بل خوفاً من «" + txt["buyer_fear"] + "». تقديم «" + txt["trust_trigger"] + "» مقدماً يحسم القرار.";
                if (closePct < 5) r.RedFlags.Add("معدل إغلاق منخفض جداً (" + closePct + "%): راجع توافق الاستهداف الإعلاني مع قدرة دفع " + Fmt(ticket) + " ج.م وسرعة الرد.");
                r.ActionSteps.Add("خلال 48 ساعة: ضع «" + txt["trust_trigger"] + "» في صدر صفحة البيع وأول رسالة تسعير للرد على «" + txt["buyer_fear"] + "».");
                r.ActionSteps.Add("خلال 14 يوماً: اضبط الاستهداف على (" + txt["persona_profile"] + ") لتوليد " + Fmt1(leadsNeed / 26.0) + " استفسار مؤهل يومياً.");
                r.ActionSteps.Add("خلال 30 يوماً: راقب صعود نسبة الإغلاق من " + closePct + "% إلى " + Fmt1(newClose) + "% لبلوغ " + Fmt(newRev) + " ج.م.");
            }
            else if (ct == "empathy_map")
            {
                double entryP = num["offer_entry_egp"], coreP = num["core_offer_egp"], leads = num["monthly_leads"];
                int directB = Math.Max(1, (int)Math.Round(leads * 0.04));
                double directRev = directB * coreP;
                int entryB = Math.Max(2, (int)Math.Round(leads * 0.18));
                int upgB = Math.Max(1, (int)Math.Round(entryB * 0.38));
                double tripRev = entryB * entryP + upgB * coreP;
                double gain = tripRev - directRev;
                r.HealthScore = Clamp(tripRev > directRev ? 86 : 64, 40, 94);
                r.HealthBadge = gain > 0 ? "نمو إيرادات القمع البيعي +" + Fmt(gain) + " ج.م/شهرياً" : "مسار بناء ثقة متدرج";
                r.ExecSummary = "في سوق يتردد فيه العميل بسبب «" + txt["what_they_hear"] + "»، البيع المباشر على البارد لـ «" + txt["product"] + "» بـ " + Fmt(coreP) + " ج.م يغلق ~" + directB + " عملاء فقط (" + Fmt(directRev) + " ج.م). إدخال خطوة معاينة «" + txt["what_they_want"] + "» بـ " + Fmt(entryP) + " ج.م يرفع إجمالي الإيراد إلى " + Fmt(tripRev) + " ج.م/شهر!";
                r.Kpis.Add(new KpiItem("إيراد البيع المباشر البارد (~4%)", Fmt(directRev) + " ج.م", "~" + directB + " عملاء فقط بسبب حاجز الشك", "warn"));
                r.Kpis.Add(new KpiItem("مشترو خطوة البداية (~18%)", entryB + " عميل/شهر", "بسعر كسر تردد " + Fmt(entryP) + " ج.م (" + Fmt(entryB * entryP) + " ج.م)", "info"));
                r.Kpis.Add(new KpiItem("المرقّون للباقة الكاملة (38%)", upgB + " تعاقد كامل", "بقيمة " + Fmt(upgB * coreP) + " ج.م بعد لمس النتيجة", "good"));
                r.Kpis.Add(new KpiItem("إجمالي إيراد مسار التعاطف", Fmt(tripRev) + " ج.م/شهر", (gain >= 0 ? "+" : "") + Fmt(gain) + " ج.م فرق شهري", "good"));
                r.TableTitle = "مقارنة البيع البارد مقابل قمع خريطة التعاطف (لكل " + Fmt(leads) + " مستفسر)";
                r.TableHeaders = new[] { "مسار البيع", "المطلوب من العميل", "عدد المشترين", "متوسط التحصيل", "الإيراد الشهري" };
                r.TableRows.Add(new[] { "1. البيع المباشر التقليدي", "دفع " + Fmt(coreP) + " ج.م فوراً قبل التجربة", directB + " عميل (4%)", Fmt(coreP) + " ج.م", Fmt(directRev) + " ج.م" });
                r.TableRows.Add(new[] { "2. المرحلة أ — خطوة كسر الخوف", txt["what_they_want"] + " بـ " + Fmt(entryP) + " ج.م", entryB + " عميل (18%)", Fmt(entryP) + " ج.م", Fmt(entryB * entryP) + " ج.م" });
                r.TableRows.Add(new[] { "3. المرحلة ب — الترقية بعد الثقة", "الترقية لـ " + txt["product"], upgB + " عميل", Fmt(coreP) + " ج.م", Fmt(upgB * coreP) + " ج.م" });
                r.TableRows.Add(new[] { "إجمالي مسار التعاطف (أ + ب)", "إبطال إشاعات السوق بالتجربة", entryB + " دخلوا القمع", "—", Fmt(tripRev) + " ج.م" });
                r.RootDiagnosis = "عندما يسمع العميل «" + txt["what_they_hear"] + "» فإنه يخشى المجازفة بـ " + Fmt(coreP) + " ج.م؛ منحُه «" + txt["what_they_want"] + "» بـ " + Fmt(entryP) + " ج.م يحوّله لمشترٍ واثق.";
                if (entryP > coreP * 0.35) r.RedFlags.Add("سعر خطوة البداية (" + Fmt(entryP) + " ج.م) مرتفع نسبياً — يُفضل إبقاؤه بين 5% و15% من الباقة الكاملة.");
                r.ActionSteps.Add("خلال 48 ساعة: ابدأ رسالتك بتسمية هاجس «" + txt["what_they_hear"] + "» واعرض خطوة التجربة الآمنة بدلاً من الإلحاح البيعي.");
                r.ActionSteps.Add("خلال 14 يوماً: قدّم عرض الـ " + Fmt(entryP) + " ج.م للـ " + Fmt(leads) + " مستفسر لضم أول " + entryB + " عميل مجرّب.");
                r.ActionSteps.Add("خلال 30 يوماً: اخصم قيمة الـ " + Fmt(entryP) + " ج.م لكل عميل يرقّي للباقة الكاملة (" + Fmt(coreP) + " ج.م) خلال 7 أيام.");
            }
            else if (ct == "customer_journey")
            {
                double msgs = num["daily_msgs"], delay = num["reply_delay_min"], curConv = num["current_conv_pct"] / 100.0, netOrd = num["avg_order_egp"], days = num["work_days_month"];
                double moMsgs = msgs * days, curOrds = moMsgs * curConv, curProf = curOrds * netOrd;
                double f5 = delay > 5 ? (delay > 30 ? 1.38 : 1.18) : 1.03;
                double fInst = delay > 1 ? (delay > 30 ? 1.65 : (delay > 10 ? 1.35 : 1.12)) : 1.02;
                double c5 = Math.Min(0.65, curConv * f5), cInst = Math.Min(0.75, curConv * fInst);
                double p5 = moMsgs * c5 * netOrd, pInst = moMsgs * cInst * netOrd, lostMo = Math.Max(0, pInst - curProf);
                r.HealthScore = Clamp(delay <= 2 ? 90 : (delay <= 10 ? 74 : (delay <= 30 ? 50 : 26)), 15, 95);
                r.HealthBadge = delay > 15 ? "نزيف سرعة استجابة: ~" + Fmt(lostMo) + " ج.م ربح ضائع/شهر" : "زمن استجابة تنافسي قابل للأتمتة 24/7";
                r.ExecSummary = "من إجمالي " + Fmt(moMsgs) + " رسالة شهرياً بتأخير " + Fmt1(delay) + " دقيقة وتحويل " + num["current_conv_pct"] + "%، تحقق حالياً ~" + Fmt(curOrds) + " بيعة بصافي ربح " + Fmt(curProf) + " ج.م/شهر. خفض زمن الرد لأقل من 10 ثوانٍ 24/7 يرفع التحويل إلى " + Fmt1(cInst * 100) + "% وينقذ +" + Fmt(lostMo) + " ج.م صافي شهرياً!";
                r.Kpis.Add(new KpiItem("صافي ربح الرسائل بالوضع الحالي", Fmt(curProf) + " ج.م/شهر", "~" + Fmt(curOrds) + " بيعة من " + Fmt(moMsgs) + " رسالة", "info"));
                r.Kpis.Add(new KpiItem("زمن تأخير الرد الأول", Fmt1(delay) + " دقيقة", "المعيار الذهبي للسوشيال وواتساب < 1 دقيقة", delay <= 5 ? "good" : (delay <= 20 ? "warn" : "bad")));
                r.Kpis.Add(new KpiItem("الربح الشهري المسترد بالرد الفوري", "+" + Fmt(lostMo) + " ج.م/شهر", "يرفع البيعات إلى ~" + Fmt(moMsgs * cInst) + " بيعة/شهر", "good"));
                r.Kpis.Add(new KpiItem("النزيف السنوي لتأخير الرسائل", Fmt(lostMo * 12) + " ج.م/سنة", "من نفس ميزانية إعلاناتك بصفر صرف إضافي!", lostMo > 5000 ? "bad" : "warn"));
                r.TableTitle = "جدول مقارنة سرعة الاستجابة وأثرها على قمع المبيعات الشهري";
                r.TableHeaders = new[] { "مستوى سرعة الرد", "زمن الاستجابة", "نسبة التحويل", "البيعات الشهرية", "صافي الربح الشهري" };
                r.TableRows.Add(new[] { "1. وضعك اليدوي الحالي", Fmt1(delay) + " دقيقة", Fmt1(curConv * 100) + "%", Fmt(curOrds) + " بيعة", Fmt(curProf) + " ج.م" });
                r.TableRows.Add(new[] { "2. تحسين الرد اليدوي", "< 5 دقائق", Fmt1(c5 * 100) + "%", Fmt(moMsgs * c5) + " بيعة", Fmt(p5) + " ج.م (+" + Fmt(p5 - curProf) + ")" });
                r.TableRows.Add(new[] { "3. أتمتة الرد الذكي 24/7 (المستهدف)", "< 10 ثوانٍ", Fmt1(cInst * 100) + "%", Fmt(moMsgs * cInst) + " بيعة", Fmt(pInst) + " ج.م (+" + Fmt(lostMo) + ")" });
                r.RootDiagnosis = "المشتري الجاهز يراسل 3 صفحات في نفس الدقيقة؛ الصفحة التي ترد في أول 10 ثوانٍ بالسعر والتفاصيل تحسم البيعة قبل أن يبرد العميل خلال الـ " + Fmt1(delay) + " دقيقة.";
                if (delay > 15) r.RedFlags.Add("خطر برود الليدز: التأخير فوق 15 دقيقة يضيع أكثر من 40% من فرص الإغلاق خصوصاً خارج مواعيد العمل الرسمية.");
                r.ActionSteps.Add("خلال 48 ساعة: وحّد ردود الأسئلة الـ 5 المتكررة (السعر، الباقات، الشحن، الضمان، الطلب) بلغة حاسمة.");
                r.ActionSteps.Add("خلال 14 يوماً: فعّل الرد والتأهيل الآلي الفوري (< 10 ثوانٍ) على مدار 24/7 على الصفحة وواتساب.");
                r.ActionSteps.Add("خلال 30 يوماً: أضف رسالة متابعة تلقائية بعد 24 ساعة للمترددين لاسترداد +" + Fmt(lostMo) + " ج.م صافي شهرياً.");
            }
            else if (ct == "competitor_analysis")
            {
                double deal = num["avg_deal_egp"], dealsMo = num["monthly_deals"], gmPct = num["gross_margin_pct"];
                double curRev = deal * dealsMo, curProf = curRev * (gmPct / 100.0), uCost = deal * (1.0 - gmPct / 100.0);
                double cutP = deal * 0.90, cutUProf = cutP - uCost, cutProfSame = cutUProf * dealsMo;
                int dealsNeed = cutUProf > 0 ? (int)Math.Ceiling(curProf / cutUProf) : 999999;
                double volNeedPct = cutUProf > 0 ? (((dealsNeed - dealsMo) / dealsMo) * 100.0) : 999.0;
                int edgeDeals = (int)Math.Ceiling(dealsMo * 1.16);
                double edgeProf = edgeDeals * (deal - uCost);
                r.HealthScore = Clamp(gmPct >= 25 ? 84 : (gmPct >= 15 ? 66 : 42), 25, 94);
                r.HealthBadge = cutUProf <= 0 ? "تحذير قاتل: خصم 10% يحولك للبيع بالخسارة!" : "رفض حرق السعر يحمي " + Fmt(curProf - cutProfSame) + " ج.م ربح/شهر";
                r.ExecSummary = "في قطاع «" + txt["sector"] + "»، النزول بالسعر 10% لمجاراة حارقي الأسعار يخفض ربحك الشهري من " + Fmt(curProf) + " إلى " + Fmt(cutProfSame) + " ج.م، ويجبرك على زيادة الطلبيات " + (cutUProf > 0 ? "+" + Fmt(volNeedPct) + "%" : "(مستحيل — خسارة)") + " لمجرد تعويض الخصم! التمسك بسعرك مع ضمان «" + txt["your_edge"] + "» يرفع الربح إلى " + Fmt(edgeProf) + " ج.م/شهر.";
                r.Kpis.Add(new KpiItem("مجمل ربحك بسعرك الكامل", Fmt(curProf) + " ج.م/شهر", "من مبيعات " + Fmt(curRev) + " ج.م (هامش " + gmPct + "%)", "good"));
                r.Kpis.Add(new KpiItem("خسارة الربح لو حرقت السعر 10%", "-" + Fmt(curProf - cutProfSame) + " ج.م/شهر", cutUProf > 0 ? "تحتاج +" + Fmt(volNeedPct) + "% مبيعات أكثر لتعويض الخصم!" : "خصم 10% يلتهم هامشك بالكامل!", "bad"));
                r.Kpis.Add(new KpiItem("الربح عند التميز بالضمان (+16%)", Fmt(edgeProf) + " ج.م/شهر", "+" + Fmt(edgeProf - curProf) + " ج.م نمو صافي بدون خصم", "good"));
                r.Kpis.Add(new KpiItem("الفارق السنوي لدرع القيمة", "+" + Fmt((edgeProf - cutProfSame) * 12) + " ج.م/سنة", "مقارنةً بالانزلاق لحرب حرق الأسعار", "info"));
                r.TableTitle = "جدول المقارنة المالية: حرب حرق الأسعار مقابل التموضع بضمان القيمة";
                r.TableHeaders = new[] { "الاستراتيجية التنافسية", "متوسط الطلبية", "ربح الطلبية", "الطلبيات الشهرية", "مجمل الربح الشهري" };
                r.TableRows.Add(new[] { "1. وضعك الحالي بسعرك الطبيعي", Fmt(deal) + " ج.م", Fmt(deal - uCost) + " ج.م", Fmt(dealsMo), Fmt(curProf) + " ج.م" });
                r.TableRows.Add(new[] { "2. فخ حرق السعر (-10%)", Fmt(cutP) + " ج.م", Fmt(cutUProf) + " ج.م", Fmt(dealsMo), Fmt(cutProfSame) + " ج.م" });
                r.TableRows.Add(new[] { "3. المبيعات اللازمة فقط لتعويض الخصم", Fmt(cutP) + " ج.م", Fmt(cutUProf) + " ج.م", cutUProf > 0 ? Fmt(dealsNeed) + " طلبية!" : "مستحيل", Fmt(curProf) + " ج.م (إرهاق بلا مكسب)" });
                r.TableRows.Add(new[] { "4. درع القيمة المضمونة (الموصى به)", Fmt(deal) + " ج.م", Fmt(deal - uCost) + " ج.م", edgeDeals + " (+16%)", Fmt(edgeProf) + " ج.م (+" + Fmt(edgeProf - curProf) + ")" });
                r.RootDiagnosis = "المنافس الذي يحرق السعر يقع حتماً في تقصير «" + txt["comp_weakness"] + "». العميل الجاد يدفع " + Fmt(deal) + " ج.م كاملة مقابل ضمان مكتوب: «" + txt["your_edge"] + "».";
                if (gmPct <= 15) r.RedFlags.Add("هامش ربحك حساس جداً (" + gmPct + "%): أي خصم غير محسوب بـ 5%–10% يمحو معظم صافي ربحك.");
                r.ActionSteps.Add("خلال 48 ساعة: امنع الخصم السعري العشوائي وضع ضمان «" + txt["your_edge"] + "» كبند رسمي في عروضك.");
                r.ActionSteps.Add("خلال 14 يوماً: استهدف 15 عميلاً متضررين من «" + txt["comp_weakness"] + "» بطلبية اختبارية مضمونة بسعرك الكامل.");
                r.ActionSteps.Add("خلال 30 يوماً: ثبّت عقود توريد متكررة للوصول إلى " + edgeDeals + " طلبية بربح " + Fmt(edgeProf) + " ج.م/شهر.");
            }
            else if (ct == "market_segmentation")
            {
                double singleP = num["current_single_price_egp"], lowP = num["low_budget_egp"], vipP = num["vip_budget_egp"];
                int totC = (int)Math.Round(num["monthly_clients"]);
                double midP = Math.Round((lowP * 0.35 + vipP * 0.55) / 50.0) * 50.0;
                double singleRev = singleP * totC;
                int cLow = Math.Max(1, (int)Math.Round(totC * 0.25));
                int cVip = Math.Max(1, (int)Math.Round(totC * 0.20));
                int cMid = Math.Max(1, totC - cLow - cVip);
                double tierRev = cLow * lowP + cMid * midP + cVip * vipP;
                double arpu = tierRev / totC, diff = tierRev - singleRev;
                r.HealthScore = Clamp(diff > 0 ? 87 : 68, 45, 95);
                r.HealthBadge = diff >= 0 ? "نمو إيرادات التسعير الثلاثي +" + Fmt(diff) + " ج.م/شهر" : "ارفع سقف باقة VIP لتعظيم المتوسط";
                r.ExecSummary = "البيع بسعر موحد (" + Fmt(singleP) + " ج.م) لـ " + totC + " عميل يحقق " + Fmt(singleRev) + " ج.م/شهر. هندسة التسعير الثلاثي (بداية " + Fmt(lowP) + " • أساسية " + Fmt(midP) + " • VIP " + Fmt(vipP) + " ج.م) ترفع متوسط العميل إلى " + Fmt(arpu) + " ج.م وتحقق " + Fmt(tierRev) + " ج.م/شهر.";
                r.Kpis.Add(new KpiItem("إيراد السعر الموحد الحالي", Fmt(singleRev) + " ج.م/شهر", totC + " عميل × " + Fmt(singleP) + " ج.م", "info"));
                r.Kpis.Add(new KpiItem("سعر الباقة الوسطى المحسوب", Fmt(midP) + " ج.م", "يجذب ~55% من العملاء كأفضل قيمة", "good"));
                r.Kpis.Add(new KpiItem("إيراد التسعير الثلاثي المتوقع", Fmt(tierRev) + " ج.م/شهر", "متوسط العميل: " + Fmt(arpu) + " ج.م", tierRev >= singleRev ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("الأثر السنوي لتجزئة الشرائح", (diff >= 0 ? "+" : "") + Fmt(diff * 12) + " ج.م/سنة", "من نفس عدد العملاء بدون تكلفة إضافية", diff >= 0 ? "good" : "warn"));
                r.TableTitle = "مصفوفة باقات التسعير الثلاثي (Good / Better / Best)";
                r.TableHeaders = new[] { "الشريحة والباقة", "السعر المعتمد", "الحصة", "عدد العملاء", "الإيراد الشهري" };
                r.TableRows.Add(new[] { "1. باقة البداية الاقتصادية (Good)", Fmt(lowP) + " ج.م", "25%", cLow + " عميل", Fmt(cLow * lowP) + " ج.م" });
                r.TableRows.Add(new[] { "2. الباقة الأساسية الأكثر طلباً ★ (Better)", Fmt(midP) + " ج.م", "55%", cMid + " عميل", Fmt(cMid * midP) + " ج.م" });
                r.TableRows.Add(new[] { "3. باقة الـ VIP الشاملة (Best)", Fmt(vipP) + " ج.م", "20%", cVip + " عميل", Fmt(cVip * vipP) + " ج.م" });
                r.TableRows.Add(new[] { "الإجمالي مقابل السعر الموحد", "متوسط " + Fmt(arpu) + " ج.م", "100%", totC + " عميل", Fmt(tierRev) + " ج.م (بدل " + Fmt(singleRev) + ")" });
                r.RootDiagnosis = "وجود باقة VIP بـ " + Fmt(vipP) + " ج.م يعمل كمرساة نفسية (Price Anchor) تجعل الباقة الوسطى (" + Fmt(midP) + " ج.م) الصفقة المفضلة، بينما تمنع باقة الـ " + Fmt(lowP) + " ج.م ضياع العميل المتردد.";
                if (tierRev < singleRev) r.RedFlags.Add("سعرك الموحد الحالي (" + Fmt(singleP) + " ج.م) أعلى من متوسط الشرائح — ارفع باقة الـ VIP فوق " + Fmt(singleP * 2.4) + " ج.م.");
                r.ActionSteps.Add("خلال 48 ساعة: اعرض باقات «" + txt["core_service"] + "» الثلاث في جدول واحد يبدأ بباقة الـ VIP (" + Fmt(vipP) + " ج.م).");
                r.ActionSteps.Add("خلال 14 يوماً: ضع شارة «الأكثر طلباً» على الباقة الوسطى (" + Fmt(midP) + " ج.م) لتوجيه أغلبية الـ " + totC + " عميل إليها.");
                r.ActionSteps.Add("خلال 30 يوماً: فعّل مسار ترقية ينقل عملاء باقة الـ " + Fmt(lowP) + " ج.م للباقة الأساسية مقابل سداد الفرق.");
            }
            else if (ct == "value_prop")
            {
                double days = num["days_to_first_win"], price = num["offer_price_egp"], props = num["monthly_proposals"], curWin = num["current_win_pct"] / 100.0;
                double curDeals = props * curWin, curRev = curDeals * price;
                double spFactor = days <= 2 ? 1.60 : (days <= 7 ? 1.42 : 1.25);
                double newWin = Math.Min(0.75, curWin * spFactor), newDeals = props * newWin, newRev = newDeals * price, extra = newRev - curRev;
                int spScore = days <= 2 ? 95 : (days <= 7 ? 80 : (days <= 21 ? 60 : 38));
                r.HealthScore = Clamp(spScore * 0.5 + Math.Min(95, newWin * 180) * 0.5, 35, 95);
                r.HealthBadge = "رفع إغلاق العروض إلى " + Fmt1(newWin * 100) + "% (+" + Fmt(extra) + " ج.م/شهر)";
                r.ExecSummary = "من أصل " + Fmt(props) + " عرض سعر شهرياً بقيمة " + Fmt(price) + " ج.م تغلق حالياً " + num["current_win_pct"] + "% (" + Fmt(curRev) + " ج.م). صياغة العرض حول نتيجة «" + txt["dream_outcome"] + "» خلال " + days + " يوم بضمان «" + txt["risk_reversal"] + "» ترفع الإغلاق إلى " + Fmt1(newWin * 100) + "% (+" + Fmt(extra) + " ج.م/شهر).";
                r.Kpis.Add(new KpiItem("مبيعات العروض الحالية", Fmt(curRev) + " ج.م/شهر", "~" + Fmt1(curDeals) + " صفقة من " + Fmt(props) + " عرض", "info"));
                r.Kpis.Add(new KpiItem("سرعة تحقيق أول نتيجة", days + " يوم", days <= 3 ? "سرعة ممتازة تضاعف الإغلاق" : "اختصر وقت أول نتيجة تحت 3 أيام", days <= 7 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("الإغلاق المتوقع بمعادلة القيمة", Fmt1(newWin * 100) + "%", "~" + Fmt1(newDeals) + " صفقة من نفس الـ " + Fmt(props) + " عرض", "good"));
                r.Kpis.Add(new KpiItem("الزيادة الشهرية في المبيعات", "+" + Fmt(extra) + " ج.م/شهر", "+" + Fmt(extra * 12) + " ج.م سنوياً بنفس مجهود البيع", "good"));
                r.TableTitle = "تقييم أركان معادلة القيمة الأربعة (Value Equation Scorecard)";
                r.TableHeaders = new[] { "ركن معادلة القيمة", "التطبيق في عرضك", "التقييم", "الأثر على قرار المشتري" };
                r.TableRows.Add(new[] { "1. النتيجة الحلم (Dream Outcome)", txt["dream_outcome"], "مرتبطة بالعائد", "تحول السعر من مصروف إلى استثمار" });
                r.TableRows.Add(new[] { "2. اليقين والضمان (Likelihood)", txt["risk_reversal"], "ضمان يزيل التردد", "يرفع المخاطرة من كتف العميل" });
                r.TableRows.Add(new[] { "3. سرعة أول نتيجة (Time Delay)", "خلال " + days + " يوم", days <= 3 ? "فوري ممتاز" : "يحتاج محطة أولى في 48 ساعة", "العميل يفضّل الأسرع حسماً" });
                r.TableRows.Add(new[] { "4. المحصلة المالية للعروض", Fmt(props) + " عرض × " + Fmt(price) + " ج.م", "إغلاق " + Fmt1(newWin * 100) + "%", Fmt(newRev) + " ج.م/شهر (+" + Fmt(extra) + ")" });
                r.RootDiagnosis = "عندما يقرأ العميل: «نحقق لك (" + txt["dream_outcome"] + ") في (" + days + " يوم) بضمان (" + txt["risk_reversal"] + ")»، تتضاعف القيمة المدركة أمام سعر الـ " + Fmt(price) + " ج.م.";
                if (days > 14) r.RedFlags.Add("طول زمن أول نتيجة (" + days + " يوم) يضعف الحماس — صمّم خطوة تشغيل أولية يراها العميل خلال 48 ساعة.");
                r.ActionSteps.Add("خلال 48 ساعة: أعد كتابة افتتاحية عروض الأسعار بالمعادلة الثلاثية (النتيجة + الـ " + days + " يوم + الضمان).");
                r.ActionSteps.Add("خلال 14 يوماً: أضف بونص «تجهيز البداية جاهزاً عن العميل» لإلغاء عبء التنفيذ من ذهنه.");
                r.ActionSteps.Add("خلال 30 يوماً: قِس ارتفاع إغلاق الـ " + Fmt(props) + " عرضاً نحو " + Fmt1(newWin * 100) + "% لبلوغ " + Fmt(newRev) + " ج.م.");
            }
            else if (ct == "unit_economics")
            {
                double spend = num["ad_spend_egp"], leads = num["leads_count"], won = num["customers_won"];
                double aov = num["avg_order_revenue_egp"], netM = num["net_margin_pct"] / 100.0, repYr = num["repeat_orders_yr"];
                double cpl = spend / Math.Max(1.0, leads), convPct = (won / Math.Max(1.0, leads)) * 100.0;
                double profOrd = aov * netM, ltv = profOrd * repYr;
                if (won <= 0)
                {
                    r.HealthScore = 15;
                    r.HealthBadge = "🚨 حرق إعلاني كامل (صفر مبيعات محققة من الحملة!)";
                    r.ExecSummary = "أنفقت " + Fmt(spend) + " ج.م وجلبت " + Fmt(leads) + " رسالة بتكلفة " + Fmt1(cpl) + " ج.م للرسالة، لكن عدد المشترين (0)! المشكلة ليست في وصول الإعلان بل في انقطاع قمع الإغلاق داخل المحادثات.";
                    r.Kpis.Add(new KpiItem("تكلفة الرسالة/الليد (CPL)", Fmt1(cpl) + " ج.م", Fmt(leads) + " رسالة من " + Fmt(spend) + " ج.م", "info"));
                    r.Kpis.Add(new KpiItem("المشترون ومعدل الإغلاق", "0 مشتري (0%)", "انقطاع كامل بين الرسالة والدفع", "bad"));
                    r.Kpis.Add(new KpiItem("صافي نتيجة الحملة", "-" + Fmt(spend) + " ج.م", "خسارة 100% من الإنفاق الإعلاني", "bad"));
                    int w5 = Math.Max(1, (int)Math.Round(leads * 0.05));
                    r.Kpis.Add(new KpiItem("فرصة الإنقاذ عند إغلاق 5%", Fmt(w5 * ltv) + " ج.م", "إغلاق " + w5 + " مشتري من نفس الليدز الحالية", "warn"));
                    r.TableTitle = "خطة إنقاذ الحملة المتوقفة قبل صرف جنيه إضافي";
                    r.TableHeaders = new[] { "السيناريو", "نسبة الإغلاق", "المشترون", "ربح العملاء LTV", "صافي الحملة بعد الإعلان" };
                    int w10 = Math.Max(2, (int)Math.Round(leads * 0.10));
                    r.TableRows.Add(new[] { "1. الوضع الفعلي الحالي", "0%", "0", "0 ج.م", "-" + Fmt(spend) + " ج.م" });
                    r.TableRows.Add(new[] { "2. إنقاذ 5% من الليدز الحالية", "5%", w5.ToString(), Fmt(w5 * ltv) + " ج.م", Fmt(w5 * ltv - spend) + " ج.م" });
                    r.TableRows.Add(new[] { "3. أتمتة الرد وضمان الثقة (10%)", "10%", w10.ToString(), Fmt(w10 * ltv) + " ج.م", Fmt(w10 * ltv - spend) + " ج.م" });
                    r.RootDiagnosis = "أوقف زيادة الميزانية فوراً! دخول " + Fmt(leads) + " رسالة يثبت وجود طلب، لكن البيعة تضيع في تأخر الرد أو غياب عرض دخول مطمئن.";
                    r.RedFlags.Add("حظر توسيع الصرف الإعلاني قبل مراجعة آخر 30 محادثة وإعادة التواصل مع الـ " + Fmt(leads) + " ليد الحاليين.");
                    r.ActionSteps.Add("خلال 24 ساعة: أوقف نزيف الحملة مؤقتاً وراجع آخر 30 محادثة لتحديد سبب انسحاب العميل.");
                    r.ActionSteps.Add("خلال 7 أيام: أرسل عرض معاينة مضمون للـ " + Fmt(leads) + " عميل الذين راسلوك لاسترداد الـ " + Fmt(spend) + " ج.م.");
                    r.ActionSteps.Add("خلال 30 يوماً: أعد التشغيل فقط بعد تفعيل رد فوري < 10 ثوانٍ وتحقيق إغلاق ≥ 5%.");
                }
                else
                {
                    double cac = spend / won, ratio = spend > 0 ? (ltv / cac) : 99.0;
                    double firstNet = won * profOrd - spend, lifeNet = won * ltv - spend;
                    double roas = spend > 0 ? ((won * aov) / spend) : 99.0;
                    r.HealthScore = Clamp(ratio >= 4 ? 92 : (ratio >= 3 ? 84 : (ratio >= 1.8 ? 65 : (ratio >= 1.0 ? 44 : 22))), 15, 96);
                    r.HealthBadge = ratio >= 3 ? "حملة رابحة وجاهزة للتوسع (LTV:CAC = " + Fmt2(ratio) + "x)" : (ratio >= 1.5 ? "رابحة بهامش ضيق (" + Fmt2(ratio) + "x) — ارفع الإغلاق أولاً" : "🚨 خطر حرق إعلانات (LTV:CAC = " + Fmt2(ratio) + "x)!");
                    r.ExecSummary = "تكلفة اكتساب المشتري (CAC) هي " + Fmt(cac) + " ج.م (معدل إغلاق " + Fmt1(convPct) + "% من " + Fmt(leads) + " رسالة)، مقابل صافي قيمة عميل سنوية (LTV) " + Fmt(ltv) + " ج.م — معامل كفاءة " + Fmt2(ratio) + "x وROAS " + Fmt1(roas) + "x، بصافي ربح نهائي " + (lifeNet >= 0 ? "+" : "") + Fmt(lifeNet) + " ج.م.";
                    r.Kpis.Add(new KpiItem("تكلفة اكتساب المشتري (CAC)", Fmt(cac) + " ج.م", "تكلفة الليد " + Fmt1(cpl) + " ج.م × إغلاق " + Fmt1(convPct) + "%", cac < ltv * 0.4 ? "good" : (cac < ltv ? "warn" : "bad")));
                    r.Kpis.Add(new KpiItem("صافي قيمة العميل السنوية (LTV)", Fmt(ltv) + " ج.م", Fmt(profOrd) + " ج.م ربح الطلب × " + repYr + " مرة/سنة", "info"));
                    r.Kpis.Add(new KpiItem("معامل كفاءة الإعلان (LTV : CAC)", spend > 0 ? Fmt2(ratio) + "x" : "عضوي ∞", "المعيار الصحي للتوسع الآمن ≥ 3.0x", ratio >= 3 ? "good" : (ratio >= 1.5 ? "warn" : "bad")));
                    r.Kpis.Add(new KpiItem("صافي ربح الحملة بعد الإعلان", (lifeNet >= 0 ? "+" : "") + Fmt(lifeNet) + " ج.م", "من أول طلبية فقط: " + (firstNet >= 0 ? "+" : "") + Fmt(firstNet) + " ج.م", lifeNet > 0 ? "good" : "bad"));
                    int wonFast = (int)Math.Min(leads, Math.Round(won * 1.30));
                    double cacFast = spend / Math.Max(1, wonFast), ltvUp = ltv * 1.25;
                    r.TableTitle = "سيناريوهات مضاعفة ربحية الحملة بدون زيادة ميزانية الإعلان";
                    r.TableHeaders = new[] { "السيناريو", "المشترون", "تكلفة العميل CAC", "قيمة العميل LTV", "صافي الربح النهائي" };
                    r.TableRows.Add(new[] { "1. أداء الحملة الفعلي الحالي", Fmt(won) + " (" + Fmt1(convPct) + "%)", Fmt(cac) + " ج.م", Fmt(ltv) + " ج.م", (lifeNet >= 0 ? "+" : "") + Fmt(lifeNet) + " ج.م" });
                    r.TableRows.Add(new[] { "2. رفع الإغلاق +30% بالرد الفوري", wonFast.ToString(), Fmt(cacFast) + " ج.م", Fmt(ltv) + " ج.م", "+" + Fmt(wonFast * ltv - spend) + " ج.م" });
                    r.TableRows.Add(new[] { "3. الرد الفوري + إعادة بيع واتساب (+25% LTV)", wonFast.ToString(), Fmt(cacFast) + " ج.م", Fmt(ltvUp) + " ج.م", "+" + Fmt(wonFast * ltvUp - spend) + " ج.م" });
                    r.RootDiagnosis = ratio < 2 ? "لا تضاعف ميزانية الإعلان قبل رفع معدل إغلاق الـ " + Fmt(leads) + " رسالة؛ خفض CAC بالرد السريع يقفز بمعامل LTV:CAC فوق 3x بأمان." : "اقتصاديات الحملة قوية (" + Fmt2(ratio) + "x) وقابلة للتوسع التدريجي المنضبط.";
                    if (firstNet < 0 && lifeNet > 0) r.RedFlags.Add("تنبيه سيولة: أول طلبية لا تغطي كامل الإعلان (" + Fmt(firstNet) + " ج.م) والربح يعتمد على تكرار الشراء (" + repYr + " مرات) — متابعة واتساب للعملاء إلزامية.");
                    if (ratio < 1.5) r.RedFlags.Add("خطر حرق رأس المال: تكلفة العميل تلتهم معظم هامش ربحه.");
                    r.ActionSteps.Add("خلال 48 ساعة: " + (ratio >= 3 ? "ارفع ميزانية الحملة الرابحة تدريجياً +20% أسبوعياً." : "ثبّت الميزانية الحالية وركّز على إغلاق الـ " + Fmt(leads - won) + " ليد الذين لم يشتروا بعد."));
                    r.ActionSteps.Add("خلال 14 يوماً: فعّل الرد الفوري والمتابعة لرفع المشترين من " + Fmt(won) + " إلى " + wonFast + " بنفس الصرف.");
                    r.ActionSteps.Add("خلال 30 يوماً: أطلق حملة إعادة بيع مجانية على واتساب للـ " + Fmt(won) + " عميل لرفع LTV إلى " + Fmt(ltvUp) + " ج.م.");
                }
            }
            else if (ct == "ansoff")
            {
                double curRev = num["current_monthly_rev_egp"], bud = num["budget_egp"], m = num["margin_pct"] / 100.0;
                double beSales = Math.Ceiling(bud / m), budPct = (bud / curRev) * 100.0;
                r.HealthScore = Clamp(budPct <= 15 ? 85 : (budPct <= 30 ? 70 : 48), 30, 93);
                r.HealthBadge = budPct <= 20 ? "ميزانية تجربة آمنة لا تهدد السيولة الأساسية" : "تنبيه: ميزانية التجربة مرتفعة نسبةً لمبيعاتك الحالية";
                r.ExecSummary = "بمبيعاتك الحالية (" + Fmt(curRev) + " ج.م/شهر) في «" + txt["current_market"] + "» وهامش " + num["margin_pct"] + "%، فإن تجربة التوسع «" + txt["growth_choice"] + "» بميزانية " + Fmt(bud) + " ج.م تحتاج لمبيعات جديدة قدرها " + Fmt(beSales) + " ج.م فقط لاسترداد ميزانية التجربة بالكامل.";
                r.Kpis.Add(new KpiItem("مبيعات التعادل لتجربة التوسع", Fmt(beSales) + " ج.م", "لتغطية ميزانية التجربة (" + Fmt(bud) + " ج.م)", "info"));
                r.Kpis.Add(new KpiItem("نسبة المخاطرة من الإيراد الحالي", Fmt1(budPct) + "%", "السقف الآمن لتجارب النمو ≤ 15% من الإيراد", budPct <= 15 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("عائد تعميق السوق الحالي أولاً", "+" + Fmt(curRev * 0.18 * m) + " ج.م/شهر", "أعلى احتمال نجاح (75%) وأسرع سيولة", "good"));
                r.Kpis.Add(new KpiItem("صافي ربح التوسع المستهدف (3x)", "+" + Fmt(bud * 2.4) + " ج.م", "عند تحقيق مبيعات توسع " + Fmt(beSales * 3.4) + " ج.م", "good"));
                r.TableTitle = "مصفوفة أنسوف الرباعية لمقارنة مسارات النمو";
                r.TableHeaders = new[] { "مربع أنسوف", "التطبيق على نشاطك", "احتمال النجاح", "مبيعات تعادل التجربة", "التوصية" };
                r.TableRows.Add(new[] { "1. اختراق السوق الحالي", "زيادة البيع في " + txt["current_market"], "75% (الأقل خطراً)", Fmt(beSales * 0.7) + " ج.م", "ابدأ به لتمويل التوسع ذاتياً" });
                r.TableRows.Add(new[] { "2. تطوير سوق/محافظات جديدة", txt["growth_choice"], "55% (مخاطرة متوسطة)", Fmt(beSales) + " ج.م", "اختبر 30 يوماً بالشحن بدون إيجارات" });
                r.TableRows.Add(new[] { "3. تطوير منتج مكمل", "صنف مكمل لنفس العملاء", "50% (مخاطرة متوسطة)", Fmt(beSales * 1.1) + " ج.م", "بالطلب المسبق من كبار العملاء" });
                r.TableRows.Add(new[] { "4. التنويع الكامل", "منتج جديد لسوق جديد", "20% (خطر مرتفع)", Fmt(beSales * 2.0) + " ج.م", "مؤجل لحين تثبيت المسارين 1 و2" });
                r.RootDiagnosis = "قاعدة أنسوف تمنع فتح جبهتين مجهولتين معاً؛ نفّذ «" + txt["growth_choice"] + "» كتجربة رشيقة بسقف صارم " + Fmt(bud) + " ج.م دون أي التزامات ثابتة حتى تتجاوز مبيعات التعادل (" + Fmt(beSales) + " ج.م).";
                if (budPct > 25) r.RedFlags.Add("ميزانية التجربة تمثل " + Fmt1(budPct) + "% من مبيعاتك — قسّمها على دفعتين لحماية السيولة.");
                r.ActionSteps.Add("خلال 48 ساعة: نشّط إعادة الطلب مع عملاء «" + txt["current_market"] + "» لتمويل التجربة من الأرباح.");
                r.ActionSteps.Add("خلال 14 يوماً: ضخ أول 50% فقط (" + Fmt(bud * 0.5) + " ج.م) في «" + txt["growth_choice"] + "» وقِس استجابة الطلب.");
                r.ActionSteps.Add("خلال 30 يوماً: اعتمد التوسع الدائم فقط إذا تخطت المبيعات الجديدة " + Fmt(beSales) + " ج.م بهامش " + num["margin_pct"] + "%.");
            }
            else if (ct == "okrs")
            {
                double tot = num["quarter_total_target"], ach = num["achieved_so_far"], wksLeft = num["weeks_remaining"], team = num["team_size"];
                double elapsed = Math.Max(1.0, 13.0 - wksLeft), expNow = (tot / 13.0) * elapsed;
                double progPct = Math.Min(150.0, (ach / tot) * 100.0), rem = Math.Max(0.0, tot - ach);
                double reqWkTeam = rem / wksLeft, reqWkPerson = reqWkTeam / team;
                double curPace = ach / elapsed, projEnd = ach + curPace * wksLeft, paceRatio = expNow > 0 ? (ach / expNow) : 1.0;
                r.HealthScore = Clamp(ach >= tot ? 96 : (paceRatio >= 0.9 ? 86 : (paceRatio >= 0.65 ? 64 : 38)), 20, 96);
                r.HealthBadge = ach >= tot ? "تم تحقيق الهدف بالكامل مبكراً!" : (paceRatio >= 0.9 ? "الفريق على المسار الصحيح (On-Track)" : (paceRatio >= 0.65 ? "تأخر متوسط يحتاج رفع الإيقاع الأسبوعي" : "🚨 خطر فشل هدف الـ 90 يوم بالسرعة الحالية!"));
                r.ExecSummary = "في هدف «" + txt["main_objective"] + "» (المستهدف " + Fmt(tot) + ")، تحقق " + Fmt(ach) + " (" + Fmt1(progPct) + "%). المتبقي هو " + Fmt(rem) + " خلال " + Fmt(wksLeft) + " أسابيع، ما يتطلب إنجازاً أسبوعياً قدره " + Fmt1(reqWkTeam) + " للفريق (" + Fmt1(reqWkPerson) + " لكل فرد/أسبوع).";
                r.Kpis.Add(new KpiItem("نسبة الإنجاز الفعلي حتى اليوم", Fmt1(progPct) + "%", "تحقق " + Fmt(ach) + " من " + Fmt(tot) + " (المفترض: " + Fmt(expNow) + ")", paceRatio >= 0.85 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("المطلوب أسبوعياً من الفريق الآن", Fmt1(reqWkTeam) + " / أسبوع", "مقابل سرعتكم الحالية (" + Fmt1(curPace) + " / أسبوع)", reqWkTeam <= curPace * 1.2 ? "good" : "bad"));
                r.Kpis.Add(new KpiItem("حصة الفرد الواحد أسبوعياً", Fmt1(reqWkPerson) + " / فرد", "موزعة على " + Fmt(team) + " أفراد لمدة " + Fmt(wksLeft) + " أسابيع", "info"));
                r.Kpis.Add(new KpiItem("الإغلاق المتوقع بنفس السرعة", Fmt(projEnd) + " من " + Fmt(tot), projEnd >= tot ? "يتجاوز الهدف بنجاح!" : "عجز متوقع -" + Fmt(tot - projEnd) + " بدون تسريع", projEnd >= tot ? "good" : "bad"));
                int wMid = Math.Max(1, (int)Math.Floor(wksLeft / 2.0));
                r.TableTitle = "جدول تفكيك الـ OKRs على الأسابيع المتبقية (" + Fmt(wksLeft) + " أسابيع)";
                r.TableHeaders = new[] { "المحطة الزمنية", "المستهدف التراكمي", "مطلوب الفريق", "حصة الفرد", "حد الإنذار الأحمر" };
                r.TableRows.Add(new[] { "الوضع الحالي اليوم", Fmt(ach) + " (" + Fmt1(progPct) + "%)", Fmt1(curPace) + "/أسبوع فعلي", Fmt1(curPace / team) + "/فرد", ach < expNow * 0.8 ? "متأخر عن الجدول" : "ضمن المسار" });
                r.TableRows.Add(new[] { "الأسبوع القادم (+1 أسبوع)", Fmt(ach + reqWkTeam), "+" + Fmt1(reqWkTeam), "+" + Fmt1(reqWkPerson), "أقل من " + Fmt(ach + reqWkTeam * 0.8) });
                r.TableRows.Add(new[] { "منتصف المتبقي (+" + wMid + " أسابيع)", Fmt(ach + reqWkTeam * wMid), "+" + Fmt(reqWkTeam * wMid), "+" + Fmt1(reqWkPerson * wMid), "أقل من " + Fmt(ach + reqWkTeam * wMid * 0.85) });
                r.TableRows.Add(new[] { "نهاية الربع (+" + Fmt(wksLeft) + " أسابيع)", Fmt(tot) + " (100%)", "+" + Fmt(rem) + " إجمالي", "+" + Fmt1(rem / team) + " إجمالي", "إغلاق الهدف بالكامل" });
                r.RootDiagnosis = projEnd < tot ? "السرعة الحالية (" + Fmt1(curPace) + "/أسبوع) ستنهي الربع عند " + Fmt(projEnd) + " فقط؛ يجب رفع الإيقاع إلى " + Fmt1(reqWkTeam) + "/أسبوع بدءاً من هذا السبت." : "إيقاع الفريق ممتاز ويكفي لإغلاق الهدف في موعده بشرط استمرار مراجعة السبت الأسبوعية.";
                if (paceRatio < 0.7) r.RedFlags.Add("انحراف تنفيذي حاد: أزل أي مهام ثانوية تشتت الـ " + Fmt(team) + " أفراد عن النتيجة القياسية.");
                r.ActionSteps.Add("خلال 48 ساعة: ثبّت حصة كل فرد من الـ " + Fmt(team) + " أفراد عند (" + Fmt1(reqWkPerson) + " نتيجة مكتملة كل أسبوع).");
                r.ActionSteps.Add("كل يوم سبت (15 دقيقة): قارن المحقق الفعلي بالمستهدف الأسبوعي (" + Fmt1(reqWkTeam) + ") وفك أي عائق فوراً.");
                r.ActionSteps.Add("خلال الـ " + Fmt(wksLeft) + " أسابيع: اربط التقييم والحافز بإغلاق الـ " + Fmt(tot) + " كاملة.");
            }
            else if (ct == "pitch_deck")
            {
                double deal = num["deal_value_egp"], cMo = num["client_monthly_benefit_egp"], cYr = cMo * 12.0;
                double cNet = cYr - deal, payMo = deal / Math.Max(1.0, cMo), cRoi = (cNet / Math.Max(1.0, deal)) * 100.0;
                double pilot = Math.Round((deal * 0.30) / 100.0) * 100.0;
                r.HealthScore = Clamp(payMo <= 4 ? 91 : (payMo <= 8 ? 78 : (payMo <= 12 ? 60 : 38)), 25, 96);
                r.HealthBadge = payMo <= 6 ? "عرض B2B قوي — العميل يسترد تكلفته في " + Fmt1(payMo) + " شهر" : "يحتاج ربط العرض بوفر أسرع أو مرحلة أولية أصغر";
                r.ExecSummary = "عرض شركة «" + txt["company_name"] + "» بقيمة " + Fmt(deal) + " ج.م يولد للعميل عائداً/وفراً سنوياً قدره " + Fmt(cYr) + " ج.م (صافي مكسب العميل أول سنة: " + (cNet >= 0 ? "+" : "") + Fmt(cNet) + " ج.م بعائد " + Fmt(cRoi) + "% واسترداد في " + Fmt1(payMo) + " شهر).";
                r.Kpis.Add(new KpiItem("قيمة التعاقد المعروض (B2B)", Fmt(deal) + " ج.م", "دفعة التعاقد الأولى المقترحة (30%): " + Fmt(pilot) + " ج.م", "info"));
                r.Kpis.Add(new KpiItem("الوفر/العائد السنوي للعميل", Fmt(cYr) + " ج.م/سنة", Fmt(cMo) + " ج.م وفر شهري متكرر", "good"));
                r.Kpis.Add(new KpiItem("فترة استرداد العميل للتكلفة", Fmt1(payMo) + " شهر", "المعيار السريع لقرارات B2B ≤ 6 شهور", payMo <= 6 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("صافي مكسب العميل أول سنة", (cNet >= 0 ? "+" : "") + Fmt(cNet) + " ج.م", "عائد العميل ROI: " + Fmt(cRoi) + "%", cNet > 0 ? "good" : "bad"));
                r.TableTitle = "هيكل المذكرة التنفيذية لصفقة الـ B2B أمام صانع القرار";
                r.TableHeaders = new[] { "القسم التنفيذي", "الصياغة الرقمية في العرض", "هدف الإقناع" };
                r.TableRows.Add(new[] { "1. المصداقية وسابقة الأعمال", txt["company_name"] + " — " + txt["traction_now"], "إزالة خوف التعامل الأول" });
                r.TableRows.Add(new[] { "2. الحل والنطاق الفني", txt["growth_goal"], "علاج عنق زجاجة مكلف للعميل" });
                r.TableRows.Add(new[] { "3. الجدوى المالية للعميل", "استثمار " + Fmt(deal) + " ج.م يوفر " + Fmt(cYr) + " ج.م/سنة (استرداد " + Fmt1(payMo) + " شهر)", "تسليح مدير المشتريات بالأرقام" });
                r.TableRows.Add(new[] { "4. جدول الدفعات المرحلي", "30% تعاقد (" + Fmt(pilot) + ") • 40% تسليم • 30% تشغيل", "تسريع التوقيع الفوري" });
                r.RootDiagnosis = cNet <= 0 ? "قيمة الصفقة (" + Fmt(deal) + " ج.م) أعلى من العائد السنوي للعميل (" + Fmt(cYr) + " ج.م) — قسّم التعاقد لمرحلة أولى أصغر أو وثّق وفراً إضافياً في الهالك." : "كل شهر يؤجل فيه العميل التوقيع مع «" + txt["company_name"] + "» يكلفه خسارة وفر قدره " + Fmt(cMo) + " ج.م.";
                if (payMo > 9) r.RedFlags.Add("فترة استرداد طويلة نسبياً (" + Fmt1(payMo) + " شهر): ابدأ بمرحلة Pilot بـ " + Fmt(pilot) + " ج.م لتسريع الموافقة.");
                r.ActionSteps.Add("خلال 48 ساعة: أرسل مذكرة الصفحة الواحدة مبرزاً استرداد الـ " + Fmt(deal) + " ج.م في " + Fmt1(payMo) + " شهر.");
                r.ActionSteps.Add("خلال 14 يوماً: اعرض بدء المرحلة التأسيسية بـ " + Fmt(pilot) + " ج.م مربوطة بمؤشر قياس واضح.");
                r.ActionSteps.Add("خلال 30 يوماً: وثّق وفر الشهر الأول (" + Fmt(cMo) + " ج.م) لتثبيت العقد السنوي الكامل.");
            }
            else if (ct == "break_even")
            {
                double fc = num["fixed_costs_egp"], pr = num["unit_price_egp"], uc = num["unit_cost_egp"], curU = num["current_units_month"];
                double cm = pr - uc, cmPct = (cm / pr) * 100.0, curRev = curU * pr, curNet = curU * cm - fc;
                if (cm <= 0)
                {
                    double minPr = Math.Ceiling(uc / 0.75), beNew = Math.Ceiling(fc / Math.Max(1.0, minPr - uc));
                    r.HealthScore = 12;
                    r.HealthBadge = "🚨 خطر محاسبي حرج: البيع بسعر أقل أو مساوٍ للتكلفة المباشرة!";
                    r.ExecSummary = "تنبيه خطير: سعر بيع الفاتورة/القطعة (" + Fmt(pr) + " ج.م) أقل أو يساوي تكلفتها المباشرة (" + Fmt(uc) + " ج.م)! هامش المساهمة (" + Fmt(cm) + " ج.م) سالب أو صفر — يستحيل الوصول للتعادل مهما بعت، وخسارتك الشهرية الحالية -" + Fmt(Math.Abs(curNet)) + " ج.م!";
                    r.Kpis.Add(new KpiItem("هامش المساهمة للقطعة", Fmt(cm) + " ج.م (" + Fmt1(cmPct) + "%)", "خسارة مباشرة في كل بيعة قبل الإيجار!", "bad"));
                    r.Kpis.Add(new KpiItem("صافي الخسارة الشهرية الحالية", "-" + Fmt(Math.Abs(curNet)) + " ج.م", "عند بيع " + Fmt(curU) + " وحدة + ثابت " + Fmt(fc) + " ج.م", "bad"));
                    r.Kpis.Add(new KpiItem("أقل سعر بيع صحي مقترح (25%)", Fmt(minPr) + " ج.م", "بدلاً من " + Fmt(pr) + " ج.م حالياً", "warn"));
                    r.Kpis.Add(new KpiItem("نقطة التعادل بعد تصحيح السعر", Fmt(beNew) + " فاتورة/شهر", "مبيعات تعادل " + Fmt(beNew * minPr) + " ج.م", "info"));
                    r.TableTitle = "خطة الإنقاذ الفوري لتصحيح البيع تحت التكلفة";
                    r.TableHeaders = new[] { "السيناريو المحاسبي", "سعر البيع", "التكلفة المباشرة", "هامش القطعة", "صافي النتيجة الشهرية" };
                    double ucCut = Math.Round(uc * 0.80);
                    r.TableRows.Add(new[] { "1. الوضع الخاسر الحالي", Fmt(pr) + " ج.م", Fmt(uc) + " ج.م", Fmt(cm) + " ج.م", "-" + Fmt(Math.Abs(curNet)) + " ج.م" });
                    r.TableRows.Add(new[] { "2. تصحيح السعر لهامش 25%", Fmt(minPr) + " ج.م", Fmt(uc) + " ج.م", "+" + Fmt(minPr - uc) + " ج.م", Fmt(curU * (minPr - uc) - fc) + " ج.م" });
                    r.TableRows.Add(new[] { "3. خفض الهالك/التكلفة 20% + السعر الصحي", Fmt(minPr) + " ج.م", Fmt(ucCut) + " ج.م", "+" + Fmt(minPr - ucCut) + " ج.م", Fmt(curU * (minPr - ucCut) - fc) + " ج.م" });
                    r.RootDiagnosis = "البيع تحت التكلفة المباشرة يعني تمويل العميل من رأس مالك بـ " + Fmt(Math.Abs(cm)) + " ج.م في كل فاتورة فوق مصاريفك الثابتة (" + Fmt(fc) + " ج.م).";
                    r.RedFlags.Add("إيقاف فوري للبيع بالسعر الخاسر: عدّل التسعير أو تكلفة الوحدة اليوم قبل إصدار فواتير جديدة.");
                    r.ActionSteps.Add("اليوم فوراً: ارفع السعر إلى " + Fmt(minPr) + " ج.م على الأقل أو ألغِ الخصومات والهالك المسبب لارتفاع التكلفة إلى " + Fmt(uc) + " ج.م.");
                    r.ActionSteps.Add("خلال 7 أيام: راجع فواتير الخامات والهالك لخفض تكلفة الوحدة نحو " + Fmt(ucCut) + " ج.م.");
                    r.ActionSteps.Add("خلال 30 يوماً: استهدف " + Fmt(beNew) + " فاتورة بالسعر المصحح لتغطية الـ " + Fmt(fc) + " ج.م مصاريف ثابتة.");
                }
                else
                {
                    int beU = (int)Math.Ceiling(fc / cm);
                    double beRev = beU * pr, dayBe = beU / 26.0, mosU = curU - beU;
                    double mosPct = curU > 0 ? ((curU - beU) / curU) * 100.0 : -100.0;
                    r.HealthScore = Clamp(curNet > 0 ? (62 + Math.Min(34, mosPct * 0.8 + cmPct * 0.3)) : (35 + Math.Max(-20, mosPct * 0.3)), 15, 96);
                    r.HealthBadge = curNet >= 0 ? "فوق نقطة التعادل — صافي ربح +" + Fmt(curNet) + " ج.م/شهر (أمان " + Fmt1(mosPct) + "%)" : "⚠️ تحت التعادل بـ " + Fmt(Math.Abs(mosU)) + " فاتورة (عجز -" + Fmt(Math.Abs(curNet)) + " ج.م)";
                    r.ExecSummary = "هامش المساهمة الصافي للقطعة/الفاتورة هو " + Fmt(cm) + " ج.م (" + Fmt1(cmPct) + "%). نقطة التعادل لتغطية المصاريف الثابتة (" + Fmt(fc) + " ج.م) هي " + Fmt(beU) + " فاتورة/شهر (" + Fmt1(dayBe) + " فاتورة/يوم = " + Fmt(beRev) + " ج.م). عند مستواك الحالي (" + Fmt(curU) + " فاتورة) فإن صافي نتيجتك الشهرية " + (curNet >= 0 ? "+" : "") + Fmt(curNet) + " ج.م.";
                    r.Kpis.Add(new KpiItem("هامش المساهمة للفاتورة", Fmt(cm) + " ج.م (" + Fmt1(cmPct) + "%)", "سعر " + Fmt(pr) + " ناقص تكلفة مباشرة " + Fmt(uc) + " ج.م", cmPct >= 30 ? "good" : (cmPct >= 18 ? "warn" : "bad")));
                    r.Kpis.Add(new KpiItem("نقطة التعادل الشهرية واليومية", Fmt(beU) + " فاتورة/شهر", Fmt1(dayBe) + " فاتورة/يوم (مبيعات " + Fmt(beRev) + " ج.م)", "info"));
                    r.Kpis.Add(new KpiItem("صافي الربح / الخسارة الفعلية", (curNet >= 0 ? "+" : "") + Fmt(curNet) + " ج.م/شهر", "عند بيع " + Fmt(curU) + " فاتورة حالياً", curNet > 0 ? "good" : "bad"));
                    r.Kpis.Add(new KpiItem("هامش الأمان المالي (MoS)", curU > 0 ? Fmt1(mosPct) + "%" : "0%", mosU >= 0 ? "فائض +" + Fmt(mosU) + " فاتورة فوق التعادل" : "ينقصك " + Fmt(Math.Abs(mosU)) + " فاتورة للتعادل", mosPct >= 20 ? "good" : (mosPct >= 0 ? "warn" : "bad")));
                    int u75 = (int)Math.Round(beU * 0.75), u130 = (int)Math.Round(Math.Max(curU * 1.2, beU * 1.3));
                    double pr10 = Math.Round(pr * 1.10), baseVol = Math.Max(curU, beU), net10 = baseVol * (pr10 - uc) - fc;
                    r.TableTitle = "جدول حساسية التكلفة والحجم والربح (CVP Sensitivity Matrix)";
                    r.TableHeaders = new[] { "مستوى النشاط / السيناريو", "عدد الفواتير", "إجمالي المبيعات", "التكاليف الكلية", "صافي الربح / (الخسارة)" };
                    r.TableRows.Add(new[] { "1. ركود تحت التعادل (75%)", Fmt(u75), Fmt(u75 * pr) + " ج.م", Fmt(u75 * uc + fc) + " ج.م", "(" + Fmt(Math.Abs(u75 * cm - fc)) + ") ج.م خسارة" });
                    r.TableRows.Add(new[] { "2. نقطة التعادل الصفرية (100%)", Fmt(beU), Fmt(beRev) + " ج.م", Fmt(beU * uc + fc) + " ج.م", "0 ج.م (تغطية المصاريف)" });
                    r.TableRows.Add(new[] { "3. وضعك الفعلي الحالي", Fmt(curU), Fmt(curRev) + " ج.م", Fmt(curU * uc + fc) + " ج.م", (curNet >= 0 ? "+" : "") + Fmt(curNet) + " ج.م" });
                    r.TableRows.Add(new[] { "4. التوسع الآمن (+20% حجم)", Fmt(u130), Fmt(u130 * pr) + " ج.م", Fmt(u130 * uc + fc) + " ج.م", "+" + Fmt(u130 * cm - fc) + " ج.م" });
                    r.TableRows.Add(new[] { "5. رفع الفاتورة +10% بصنف مكمل", Fmt(baseVol), Fmt(baseVol * pr10) + " ج.م", Fmt(baseVol * uc + fc) + " ج.م", "+" + Fmt(net10) + " ج.م" });
                    r.RootDiagnosis = curNet < 0 ? "النشاط تحت التعادل بـ " + Fmt(Math.Abs(mosU)) + " فاتورة شهرياً؛ سد الفجوة اليومية (" + Fmt1(Math.Abs(mosU) / 26.0) + " فاتورة/يوم) مع منع الخصم العشوائي يوقف النزيف فوراً." : "بعد الفاتورة رقم " + Fmt(beU) + " في الشهر، كل فاتورة إضافية تضيف " + Fmt(cm) + " ج.م كاملة لصافي ربح الخزنة لأن المصاريف الثابتة تغطت بالكامل!";
                    if (cmPct < 20) r.RedFlags.Add("هامش المساهمة منخفض (" + Fmt1(cmPct) + "%): حساس جداً لأي هالك خامات أو خصومات.");
                    if (mosPct >= 0 && mosPct < 15) r.RedFlags.Add("هامش الأمان ضيق (" + Fmt1(mosPct) + "% < 20%): ارفع متوسط الفاتورة لتوسيع منطقة الأمان.");
                    r.ActionSteps.Add("خلال 48 ساعة: ثبّت تارجت التعادل اليومي أمام الفريق = " + Math.Ceiling(dayBe) + " فاتورة يومياً بقيمة " + Fmt(Math.Ceiling(dayBe) * pr) + " ج.م.");
                    r.ActionSteps.Add("خلال 14 يوماً: اقفل الخصم اليدوي واضبط الجرد لأن كل 1,000 ج.م هالك تتطلب بيع " + Math.Ceiling(1000.0 / cm) + " فاتورة إضافية لتعويضها!");
                    r.ActionSteps.Add("خلال 30 يوماً: أضف صنفاً مكملاً يرفع الفاتورة إلى " + Fmt(pr10) + " ج.م للقفز بصافي الربح إلى +" + Fmt(net10) + " ج.م/شهر.");
                }
            }
            else if (ct == "roi_calc")
            {
                double inv = num["investment_egp"], gain = num["monthly_saved_or_gained_egp"], opex = num["monthly_opex_egp"];
                double netMo = gain - opex;
                if (netMo <= 0)
                {
                    r.HealthScore = 18;
                    r.HealthBadge = "🚨 استثمار غير مجدٍ مالياً بالأرقام الحالية (العائد الصافي سالب أو صفر)";
                    r.ExecSummary = "مصروف التشغيل الشهري (" + Fmt(opex) + " ج.م) يلتهم كامل الوفر الشهري (" + Fmt(gain) + " ج.م)، لذا لن يسترد الاستثمار (" + Fmt(inv) + " ج.م) تكلفته بهذه الصيغة.";
                    r.Kpis.Add(new KpiItem("مبلغ الاستثمار المبدئي", Fmt(inv) + " ج.م", "بدون استرداد بالوضع الحالي", "bad"));
                    r.Kpis.Add(new KpiItem("صافي العائد الشهري", Fmt(netMo) + " ج.م/شهر", "وفر " + Fmt(gain) + " ناقص تشغيل " + Fmt(opex), "bad"));
                    r.Kpis.Add(new KpiItem("صافي السنة الأولى", "-" + Fmt(inv + Math.Abs(netMo) * 12) + " ج.م", "خسارة صافية", "bad"));
                    r.Kpis.Add(new KpiItem("الوفر المطلوب للاسترداد في 6 شهور", Fmt(opex + Math.Ceiling(inv / 6.0)) + " ج.م/شهر", "الحد الأدنى لقبول القرار", "info"));
                    r.TableTitle = "مقارنة العرض الخاسر مقابل بديل الأنظمة الأوفلاين";
                    r.TableHeaders = new[] { "البديل", "التكلفة المبدئية", "التشغيل الشهري", "صافي الشهر", "صافي السنة الأولى" };
                    r.TableRows.Add(new[] { "1. العرض الحالي", Fmt(inv) + " ج.م", Fmt(opex) + " ج.م", Fmt(netMo) + " ج.م", "-" + Fmt(inv - netMo * 12) + " ج.م" });
                    r.TableRows.Add(new[] { "2. بديل أوفلاين بدون اشتراك مرهق", Fmt(inv) + " ج.م", "0 ج.م", "+" + Fmt(gain) + " ج.م", Fmt(gain * 12 - inv) + " ج.م" });
                    r.RootDiagnosis = "ارفض التوقيع على اشتراك شهري يبتلع الوفر التشغيلي واستبدله بنظام Offline-First منخفض التكلفة الجارية.";
                    r.RedFlags.Add("تجميد الصرف لحين خفض مصروف التشغيل الشهري تحت 20% من الوفر المتوقع.");
                    r.ActionSteps.Add("اليوم: أوقف اعتماد هذا العرض وطالب ببديل أوفلاين بدون مصروف شهري ضخم.");
                    r.ActionSteps.Add("خلال 7 أيام: تحقّق ميدانياً من البنود التي توفر " + Fmt(opex + Math.Ceiling(inv / 6.0)) + " ج.م/شهر على الأقل.");
                    r.ActionSteps.Add("خلال 30 يوماً: اختبر الحل على فرع أو خط واحد قبل التعميم.");
                }
                else
                {
                    double payMo = inv / netMo;
                    int payDays = Math.Max(1, (int)Math.Round(payMo * 30.0));
                    double n3 = netMo * 3 - inv, n6 = netMo * 6 - inv, n12 = netMo * 12 - inv, n24 = netMo * 24 - inv;
                    double roi12 = (n12 / inv) * 100.0;
                    r.HealthScore = Clamp(payDays <= 60 ? 94 : (payDays <= 150 ? 84 : (payDays <= 300 ? 68 : 45)), 25, 97);
                    r.HealthBadge = payDays <= 90 ? "جدوى ممتازة — يسترد كامل تكلفته خلال " + payDays + " يوماً فقط!" : "استثمار رابح يسترد تكلفته في " + Fmt1(payMo) + " شهر";
                    r.ExecSummary = "استثمار " + Fmt(inv) + " ج.م يولد صافي تدفق شهري +" + Fmt(netMo) + " ج.م (بعد مصروف تشغيل " + Fmt(opex) + " ج.م)، فيسترد رأس ماله بالكامل في " + payDays + " يوماً (" + Fmt1(payMo) + " شهر) ويحقق +" + Fmt(n12) + " ج.م صافي السنة الأولى (ROI = " + Fmt(roi12) + "%).";
                    r.Kpis.Add(new KpiItem("فترة استرداد رأس المال", payDays + " يوم (" + Fmt1(payMo) + " شهر)", "المعيار الممتاز ≤ 6 شهور", payMo <= 6 ? "good" : "warn"));
                    r.Kpis.Add(new KpiItem("صافي التدفق الشهري المضاف", "+" + Fmt(netMo) + " ج.م/شهر", Fmt(gain) + " وفر ناقص " + Fmt(opex) + " تشغيل", "good"));
                    r.Kpis.Add(new KpiItem("صافي ربح السنة الأولى", (n12 >= 0 ? "+" : "") + Fmt(n12) + " ج.م", "معدل العائد السنوي ROI: " + Fmt(roi12) + "%", n12 > 0 ? "good" : "warn"));
                    r.Kpis.Add(new KpiItem("تكلفة تأجيل القرار شهراً", "-" + Fmt(netMo) + " ج.م", "فرصة ووثر ضائع كل شهر تأخير", "info"));
                    r.TableTitle = "جدول التدفقات النقدية المتراكمة واسترداد الاستثمار (24 شهراً)";
                    r.TableHeaders = new[] { "الأفق الزمني", "إجمالي الوفر والعائد", "الاستثمار والتشغيل", "صافي الربح التراكمي", "معدل العائد ROI" };
                    r.TableRows.Add(new[] { "نهاية 3 شهور", Fmt(gain * 3) + " ج.م", Fmt(inv + opex * 3) + " ج.م", (n3 >= 0 ? "+" : "") + Fmt(n3) + " ج.م", Fmt((n3 / inv) * 100) + "%" });
                    r.TableRows.Add(new[] { "نهاية 6 شهور", Fmt(gain * 6) + " ج.م", Fmt(inv + opex * 6) + " ج.م", (n6 >= 0 ? "+" : "") + Fmt(n6) + " ج.م", Fmt((n6 / inv) * 100) + "%" });
                    r.TableRows.Add(new[] { "نهاية 12 شهراً (سنة)", Fmt(gain * 12) + " ج.م", Fmt(inv + opex * 12) + " ج.م", (n12 >= 0 ? "+" : "") + Fmt(n12) + " ج.م", Fmt(roi12) + "%" });
                    r.TableRows.Add(new[] { "نهاية 24 شهراً (سنتان)", Fmt(gain * 24) + " ج.م", Fmt(inv + opex * 24) + " ج.م", "+" + Fmt(n24) + " ج.م", Fmt((n24 / inv) * 100) + "%" });
                    r.RootDiagnosis = "مقارنة تكلفة الاستثمار (" + Fmt(inv) + " ج.م) بنزيف التأجيل الشهري (" + Fmt(netMo) + " ج.م/شهر) تحسم القرار مالياً لصالح التنفيذ الفوري واسترداد التكلفة في " + payDays + " يوماً.";
                    if (payMo > 12) r.RedFlags.Add("استرداد أطول من سنة (" + Fmt1(payMo) + " شهر): تفاوض على تقسيط الدفعة من الوفر الشهري.");
                    r.ActionSteps.Add("خلال 48 ساعة: وثّق خط الأساس الحالي للهدر/المبيعات قبل بدء التنفيذ.");
                    r.ActionSteps.Add("خلال 14 يوماً: شغّل الحل وقِس تحقق أول +" + Fmt(netMo * 0.5) + " ج.م وفر فعلي.");
                    r.ActionSteps.Add("عند اليوم " + payDays + ": بعد استرداد الـ " + Fmt(inv) + " ج.م بالكامل، وجّه 30% من الفائض لتطوير الحلقة التالية ذاتياً.");
                }
            }
            else if (ct == "budget_cashflow")
            {
                double cin = num["cash_in_egp"], cout = num["cash_out_egp"], ar = num["overdue_ar_egp"], ap = num["urgent_ap_egp"], res = num["cash_reserve_egp"];
                double netMo = cin - cout, netLiq = res - ap, runway = res / Math.Max(1.0, cout);
                double res50 = res + ar * 0.5 - ap, run50 = Math.Max(0, res50) / Math.Max(1.0, cout * 0.92);
                r.HealthScore = Clamp((netMo >= 0 ? 60 : 28) + Math.Min(34, runway * 10) - (netLiq < 0 ? 22 : 0), 12, 96);
                r.HealthBadge = (netMo < 0 && runway < 2) ? "🚨 أزمة سيولة حرجة — الخزنة تحت حد الأمان!" : (netMo < 0 ? "تحذير استنزاف نقدي (-" + Fmt(Math.Abs(netMo)) + " ج.م/شهر)" : (runway >= 3 ? "مركز نقدي قوي وآمن" : "تدفق موجب لكن احتياطي الخزنة يحتاج تدعيم"));
                r.ExecSummary = "صافي التدفق النقدي هو " + (netMo >= 0 ? "+" : "") + Fmt(netMo) + " ج.م/شهر. الخزنة الحالية (" + Fmt(res) + " ج.م) تغطي " + Fmt1(runway) + " شهر مصروفات، وبعد سداد التزامات الموردين العاجلة (" + Fmt(ap) + " ج.م) تتبقى سيولة حرة " + Fmt(netLiq) + " ج.م، بينما توجد " + Fmt(ar) + " ج.م مجمدة في مديونيات العملاء!";
                r.Kpis.Add(new KpiItem("صافي التدفق النقدي الشهري", (netMo >= 0 ? "+" : "") + Fmt(netMo) + " ج.م", "تحصيل " + Fmt(cin) + " ناقص مدفوعات " + Fmt(cout), netMo > 0 ? "good" : "bad"));
                r.Kpis.Add(new KpiItem("شهور أمان الخزنة (Runway)", Fmt1(runway) + " شهر", "المعيار المالي الآمن ≥ 3.0 شهور تشغيل", runway >= 3 ? "good" : (runway >= 1.5 ? "warn" : "bad")));
                r.Kpis.Add(new KpiItem("السيولة الحرة بعد الموردين العاجلين", Fmt(netLiq) + " ج.م", "خزنة " + Fmt(res) + " ناقص موردين " + Fmt(ap) + " ج.م", netLiq >= 0 ? "info" : "bad"));
                r.Kpis.Add(new KpiItem("مديونيات معطلة عند العملاء (AR)", Fmt(ar) + " ج.م", "تحصيل 50% يضخ +" + Fmt(ar * 0.5) + " ج.م فوراً", ar > cin * 0.4 ? "warn" : "info"));
                r.TableTitle = "جدول اختبار تحمل الخزنة والسيولة (Treasury Stress Test)";
                r.TableHeaders = new[] { "السيناريو النقدي", "التدفق الشهري", "الخزنة الصافية بعد الموردين", "شهور الأمان", "المخاطرة" };
                r.TableRows.Add(new[] { "1. الوضع الحالي بدون تحصيل المتأخرات", (netMo >= 0 ? "+" : "") + Fmt(netMo) + " ج.م", Fmt(netLiq) + " ج.م", Fmt1(Math.Max(0, netLiq) / Math.Max(1.0, cout)) + " شهر", netLiq < 0 ? "حرجة 🔴" : "مراقبة 🟡" });
                r.TableRows.Add(new[] { "2. تحصيل 50% من المديونيات المتأخرة", (netMo >= 0 ? "+" : "") + Fmt(netMo) + " ج.م", Fmt(res50) + " ج.م", Fmt1(run50) + " شهر", "مستقرة 🔵" });
                r.TableRows.Add(new[] { "3. تحصيل 80% + ترشيد 8% مصروفات", "+" + Fmt(cin - cout * 0.92) + " ج.م", Fmt(res + ar * 0.8 - ap) + " ج.م", Fmt1(Math.Max(0, res + ar * 0.8 - ap) / Math.Max(1.0, cout * 0.92)) + " شهر", "حصينة 🟢" });
                r.RootDiagnosis = "الشركات تتعثر بنفاد السيولة لا بقلة المبيعات الورقية؛ لديك " + Fmt(ar) + " ج.م أموال معطلة لدى العملاء بالخارج في مقابل التزامات عاجلة بـ " + Fmt(ap) + " ج.م.";
                if (netLiq < 0) r.RedFlags.Add("عجز سيولة عاجل: التزامات الموردين (" + Fmt(ap) + " ج.م) تتجاوز كاش الخزنة (" + Fmt(res) + " ج.م) — سرّع التحصيل وجدول الموردين اليوم.");
                if (ar > cin * 0.5) r.RedFlags.Add("تضخم البيع الآجل (" + Fmt(ar) + " ج.م): أوقف التوريد الآجل الجديد لأي عميل متأخر السداد.");
                r.ActionSteps.Add("خلال 48 ساعة: أطلق موجة تحصيل منظمة لمديونيات الـ " + Fmt(ar) + " ج.م بخصم تعجيل سداد 3% كاش لجمع +" + Fmt(ar * 0.4) + " ج.م.");
                r.ActionSteps.Add("خلال 14 يوماً: اربط جدول سداد التزامات الـ " + Fmt(ap) + " ج.م بالتدفقات المحصلة فعلياً.");
                r.ActionSteps.Add("خلال 30 يوماً: جنّب 10% من كل تحصيل شهري لبناء خزنة أمان تغطي " + Fmt(cout * 3) + " ج.م (3 شهور).");
            }
            else if (ct == "gap_analysis")
            {
                double cur = num["current_monthly_egp"], trg = num["target_monthly_egp"], pps = num["profit_per_sale_egp"], days = num["work_days_month"];
                double gap = trg - cur;
                int curS = (int)Math.Round(cur / pps), totSame = (int)Math.Ceiling(trg / pps), addMo = (int)Math.Ceiling(gap / pps);
                double addDay = addMo / days, pps20 = Math.Round(pps * 1.20);
                int totCombo = (int)Math.Ceiling(trg / pps20), addComboMo = Math.Max(0, totCombo - curS);
                double addComboDay = addComboMo / days, mult = cur > 0 ? (trg / cur) : 5.0;
                r.HealthScore = Clamp(mult <= 2.5 ? 86 : (mult <= 4 ? 72 : 55), 35, 94);
                r.HealthBadge = "فجوة " + Fmt(gap) + " ج.م = +" + Fmt1(addComboDay) + " إلى +" + Fmt1(addDay) + " بيعة إضافية يومياً";
                r.ExecSummary = "للانتقال من " + Fmt(cur) + " إلى " + Fmt(trg) + " ج.م صافي شهرياً، تبلغ الفجوة " + Fmt(gap) + " ج.م/شهر. تفكيكها يعني: إما +" + Fmt1(addDay) + " بيعة إضافية يومياً بنفس ربح البيعة (" + Fmt(pps) + " ج.م)، أو +" + Fmt1(addComboDay) + " بيعة يومياً فقط عند رفع ربح البيعة 20% (" + Fmt(pps20) + " ج.م)!";
                r.Kpis.Add(new KpiItem("الفجوة المالية الشهرية", Fmt(gap) + " ج.م/شهر", "نمو من " + Fmt(cur) + " إلى " + Fmt(trg) + " ج.م", "info"));
                r.Kpis.Add(new KpiItem("التارجت اليومي الإضافي (نفس الهامش)", "+" + Fmt1(addDay) + " بيعة/يوم", "+" + Fmt(addMo) + " بيعة/شهر × " + Fmt(pps) + " ج.م", addDay <= 10 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("التارجت الذكي (+20% ربح البيعة)", "+" + Fmt1(addComboDay) + " بيعة/يوم", "عند رفع صافي البيعة إلى " + Fmt(pps20) + " ج.م", "good"));
                r.Kpis.Add(new KpiItem("صافي الدخل السنوي عند الهدف", Fmt(trg * 12) + " ج.م/سنة", "زيادة +" + Fmt(gap * 12) + " ج.م سنوياً", "good"));
                r.TableTitle = "مصفوفة الروافع الثلاث لسد فجوة الـ " + Fmt(gap) + " ج.م شهرياً";
                r.TableHeaders = new[] { "الرافعة التنفيذية", "ربح البيعة", "إجمالي البيعات الشهرية", "الزيادة اليومية", "صافي الدخل المحقق" };
                r.TableRows.Add(new[] { "1. الوضع الحالي", Fmt(pps) + " ج.م", "~" + Fmt(curS) + " بيعة", "خط الأساس", Fmt(cur) + " ج.م" });
                r.TableRows.Add(new[] { "2. رافعة العدد فقط", Fmt(pps) + " ج.م", Fmt(totSame) + " (+" + addMo + ")", "+" + Fmt1(addDay) + " بيعة/يوم", Fmt(totSame * pps) + " ج.م" });
                r.TableRows.Add(new[] { "3. الرافعة المركبة (+20% باقة مكملة)", Fmt(pps20) + " ج.م", Fmt(totCombo) + " (+" + addComboMo + ")", "+" + Fmt1(addComboDay) + " بيعة/يوم", Fmt(totCombo * pps20) + " ج.م" });
                r.RootDiagnosis = "الجمع بين رفع صافي البيعة إلى " + Fmt(pps20) + " ج.م وأتمتة متابعة الرسائل يختصر الفجوة إلى +" + Fmt1(addComboDay) + " بيعة إضافية يومياً فقط.";
                if (mult > 4) r.RedFlags.Add("قفزة كبيرة (" + Fmt1(mult) + "x): قسّم الوصول لـ " + Fmt(trg) + " ج.م على مرحلتين شهريتين لضمان استقرار التشغيل.");
                r.ActionSteps.Add("خلال 48 ساعة: أضف باقة مكملة ترفع صافي البيعة من " + Fmt(pps) + " إلى " + Fmt(pps20) + " ج.م.");
                r.ActionSteps.Add("خلال 14 يوماً: راقب يومياً إغلاق +" + Fmt1(addComboDay) + " بيعة إضافية عبر الرد الفوري ومتابعة المترددين.");
                r.ActionSteps.Add("خلال 30 يوماً: قِس الإغلاق الأسبوعي (" + Fmt(trg / 4.0) + " ج.م/أسبوع) لبلوغ الـ " + Fmt(trg) + " ج.م بثبات.");
            }
            else if (ct == "swot")
            {
                double sSc = num["strength_score"], rSc = num["readiness_score"];
                int idx = (int)Math.Round((sSc * 0.55 + rSc * 0.45) * 10.0);
                r.HealthScore = Clamp(idx, 20, 96);
                r.HealthBadge = rSc < 5 ? "قوة السوق (" + sSc + "/10) مقيدة بضعف النظام الداخلي (" + rSc + "/10)" : "جاهزية استراتيجية متوازنة (" + idx + "/100)";
                r.ExecSummary = "مؤشر الجاهزية الاستراتيجية المركب هو " + idx + "/100 (صلابة الميزة والفرصة " + sSc + "/10 • جاهزية النظام الداخلي " + rSc + "/10). حوّل المحرك نقاط SWOT إلى مصفوفة TOWS الرباعية المتقاطعة للتنفيذ.";
                r.Kpis.Add(new KpiItem("قوة الميزة والفرصة السوقية", sSc + " / 10", "القدرة على كسب حصة في الفرصة المتاحة", sSc >= 7 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("انضباط وجاهزية النظام الداخلي", rSc + " / 10", "قدرة التشغيل على تحمل التوسع بلا فوضى", rSc >= 7 ? "good" : (rSc >= 5 ? "warn" : "bad")));
                r.Kpis.Add(new KpiItem("مؤشر الجاهزية الاستراتيجية", idx + " / 100", rSc < sSc ? "الأولوية لإصلاح الضعف الداخلي بالتوازي" : "توازن قوي للانطلاق", idx >= 65 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("الاستراتيجية القائدة للربع", rSc >= 6 ? "هجوم SO المباشر" : "إصلاح WO ثم توسع", "وفق مصفوفة Weihrich TOWS", "info"));
                r.TableTitle = "مصفوفة TOWS الاستراتيجية الرباعية المتقاطعة (مبنية من معطياتك)";
                r.TableHeaders = new[] { "مربع استراتيجية TOWS", "التقاطع", "الخطة التنفيذية المخصصة لنشاطك" };
                r.TableRows.Add(new[] { "1. استراتيجية الهجوم (SO)", "القوة × الفرصة", "توظيف (" + txt["strength"] + ") لفتح (" + txt["opportunity"] + ") بعرض سريع." });
                r.TableRows.Add(new[] { "2. استراتيجية الإصلاح (WO)", "الضعف × الفرصة", "علاج (" + txt["weakness"] + ") بنظام رقمي قبل مضاعفة طلبات (" + txt["opportunity"] + ")." });
                r.TableRows.Add(new[] { "3. استراتيجية التحصين (ST)", "القوة × التهديد", "الارتكاز على (" + txt["strength"] + ") لحماية العملاء والهامش أمام (" + txt["threat"] + ")." });
                r.TableRows.Add(new[] { "4. استراتيجية الطوارئ (WT)", "الضعف × التهديد", "غلق ثغرة (" + txt["weakness"] + ") فوراً حتى لا تتضاعف خسائر (" + txt["threat"] + ")." });
                r.RootDiagnosis = rSc < sSc ? "التوسع في «" + txt["opportunity"] + "» دون علاج ضعف «" + txt["weakness"] + "» (" + rSc + "/10) يضاعف الهالك في ظل «" + txt["threat"] + "»؛ اجمع بين إصلاح WO وهجوم SO." : "النظام الداخلي يدعم الانطلاق الهجومي المباشر لاقتناص «" + txt["opportunity"] + "».";
                if (rSc <= 4) r.RedFlags.Add("خطر توسع غير مؤمّن: جاهزيتك الداخلية (" + rSc + "/10) منخفضة — اضبط السيستم الداخلي في أول 14 يوماً قبل ضخ ميزانية توسع.");
                r.ActionSteps.Add("خلال 48 ساعة (مربع WT): ضع ضابطاً يومياً يغلق ثغرة «" + txt["weakness"] + "» في مواجهة «" + txt["threat"] + "».");
                r.ActionSteps.Add("خلال 14 يوماً (مربع SO): أطلق عرضاً يرتكز على «" + txt["strength"] + "» لأول 10 عملاء في «" + txt["opportunity"] + "».");
                r.ActionSteps.Add("خلال 30 يوماً: ارفع جاهزية النظام الداخلي من " + rSc + "/10 إلى 8/10 بأتمتة المتابعة والمخزون.");
            }
            else if (ct == "pestel")
            {
                double rev = num["monthly_rev_egp"], oldC = num["monthly_cogs_egp"], sh = num["cost_shock"];
                double oldG = rev - oldC, oldMp = (oldG / rev) * 100.0;
                double newC = oldC * (1.0 + sh / 100.0), inc = newC - oldC, newG = rev - newC, newMp = (newG / rev) * 100.0;
                double reqRevEgp = rev + inc, minPrUp = (inc / rev) * 100.0;
                double reqRevPct = oldMp < 95 ? (newC / Math.Max(0.05, 1.0 - oldMp / 100.0)) : reqRevEgp;
                double fullPrUp = ((reqRevPct - rev) / rev) * 100.0;
                r.HealthScore = Clamp(newG <= 0 ? 18 : (newMp >= 20 ? 74 : 44), 15, 90);
                r.HealthBadge = newG <= 0 ? "🚨 إنذار أحمر: البيع بالسعر القديم يأكل أصل رأس المال!" : "تآكل شهري -" + Fmt(inc) + " ج.م بدون تسعير الإحلال";
                r.ExecSummary = "في قطاع «" + txt["industry"] + "»، زيادة الخامات والتكاليف بنسبة " + sh + "% ترفع تكلفة الإحلال الشهرية من " + Fmt(oldC) + " إلى " + Fmt(newC) + " ج.م (+" + Fmt(inc) + " ج.م/شهر). البيع بالسعر القديم يهبط بمجمل ربحك من " + Fmt(oldG) + " إلى " + Fmt(newG) + " ج.م!";
                r.Kpis.Add(new KpiItem("زيادة تكلفة الإحلال الشهرية", "+" + Fmt(inc) + " ج.م/شهر", "تآكل سنوي -" + Fmt(inc * 12) + " ج.م من الخزنة", "bad"));
                r.Kpis.Add(new KpiItem("مجمل الربح بالسعر القديم", Fmt(newG) + " ج.م", "يهبط الهامش من " + Fmt1(oldMp) + "% إلى " + Fmt1(newMp) + "%", newG > 0 ? "warn" : "bad"));
                r.Kpis.Add(new KpiItem("تعديل السعر لحماية مبلغ الربح", "+" + Fmt1(minPrUp) + "%", "يرفع المبيعات لنفس الكمية إلى " + Fmt(reqRevEgp) + " ج.م", "info"));
                r.Kpis.Add(new KpiItem("تعديل السعر لحماية نسبة الهامش", "+" + Fmt1(fullPrUp) + "%", "يحفظ القوة الشرائية لرأس المال العامل", "good"));
                r.TableTitle = "جدول أثر التضخم وتسعير الإحلال (Replacement-Cost Matrix)";
                r.TableHeaders = new[] { "الوضع التسعيري", "المبيعات الشهرية", "تكلفة إحلال الخامة", "مجمل الربح", "نسبة الهامش" };
                r.TableRows.Add(new[] { "1. قبل موجة الزيادة", Fmt(rev) + " ج.م", Fmt(oldC) + " ج.م", Fmt(oldG) + " ج.م", Fmt1(oldMp) + "%" });
                r.TableRows.Add(new[] { "2. البيع بالسعر القديم (نزيف)", Fmt(rev) + " ج.م", Fmt(newC) + " ج.م (+" + sh + "%)", Fmt(newG) + " ج.م", Fmt1(newMp) + "%" });
                r.TableRows.Add(new[] { "3. استرداد فرق التكلفة بالجنيه", Fmt(reqRevEgp) + " (+" + Fmt1(minPrUp) + "%)", Fmt(newC) + " ج.م", Fmt(oldG) + " ج.م", Fmt1((oldG / reqRevEgp) * 100) + "%" });
                r.TableRows.Add(new[] { "4. حماية نسبة الهامش كاملة", Fmt(reqRevPct) + " (+" + Fmt1(fullPrUp) + "%)", Fmt(newC) + " ج.م", Fmt(reqRevPct - newC) + " ج.م", Fmt1(oldMp) + "%" });
                r.RootDiagnosis = "التسعير على الفاتورة القديمة عبر («" + txt["tech_readiness"] + "») يجعلك تشتري في الدورة القادمة " + Fmt((oldC / newC) * 100) + "% فقط من بضاعتك السابقة! التسعير المحاسبي الصحيح يتم على سعر الإحلال اليوم.";
                if (newG <= 0) r.RedFlags.Add("خطر تآكل رأس المال العامل: أنت تبيع بأقل من تكلفة استبدال البضاعة؛ حدّث الأسعار اليوم.");
                r.ActionSteps.Add("خلال 24 ساعة: عدّل أسعار البيع بمتوسط +" + Fmt1(minPrUp) + "% على الأقل لوقف نزيف الـ " + Fmt(inc) + " ج.م/شهر.");
                r.ActionSteps.Add("خلال 14 يوماً: حوّل «" + txt["tech_readiness"] + "» إلى معادلة تكلفة تشغيلة (BOM) تتحدث فور تغير سعر الخامة.");
                r.ActionSteps.Add("خلال 30 يوماً: حدّد صلاحية عروض الأسعار بـ 7 أيام فقط لحماية الهامش من تقلبات السوق.");
            }
            else if (ct == "porters_five")
            {
                double f1 = num["supplier_pressure"], f2 = num["rivalry_score"], f3 = num["buyer_power"], f4 = num["substitutes_threat"], f5 = num["new_entrants"];
                double tot = f1 + f2 + f3 + f4 + f5;
                int prPct = (int)Math.Round((tot / 50.0) * 100.0), attPct = 100 - prPct;
                string[] names = { "قوة تحكم الموردين", "حرق الأسعار بين المنافسين", "قوة مساومة المشترين والآجل", "تهديد البدائل الأرخص", "سهولة دخول منافسين جدد" };
                double[] vals = { f1, f2, f3, f4, f5 };
                string[] fixes = {
                    "تأهيل موردين بديلين ومنع تجاوز مورد وحيد لـ 35% من المشتريات",
                    "الارتكاز على خندق (" + txt["unique_value"] + ") وباقات القيمة لا السعر المفرد",
                    "تقليص البيع الآجل وربط أي ميزة سعرية بالسداد النقدي الفوري",
                    "رفع تكلفة التحول عنك بالضمان وخدمة ما بعد البيع",
                    "بناء عقود متكررة وقاعدة بيانات عملاء يصعب على الوافد الجديد نسخها"
                };
                int topI = 0, secI = 1;
                for (int i = 1; i < 5; i++) { if (vals[i] > vals[topI]) { secI = topI; topI = i; } else if (i != topI && vals[i] > vals[secI]) { secI = i; } }
                r.HealthScore = Clamp(attPct + 18, 22, 92);
                r.HealthBadge = prPct >= 70 ? "ضغط تنافسي شديد (" + prPct + "%) يتطلب خندق تميز صارم" : "ضغط سوقي (" + prPct + "%) قابل للتحصين";
                r.ExecSummary = "سجّل سوقك ضغطاً تنافسياً إجمالياً قدره " + prPct + "% (" + Fmt(tot) + "/50 عبر قوى بورتر الخمس)، ومؤشر حرية تسعير " + attPct + "/100. أخطر قوتين تضغطان على هامشك هما: «" + names[topI] + "» (" + vals[topI] + "/10) و«" + names[secI] + "» (" + vals[secI] + "/10).";
                r.Kpis.Add(new KpiItem("مؤشر الضغط التنافسي الكلي", prPct + "% (" + Fmt(tot) + "/50)", "كلما انخفض تحت 55% اتسع هامش ربحك", prPct >= 68 ? "bad" : (prPct >= 50 ? "warn" : "good")));
                r.Kpis.Add(new KpiItem("مؤشر حرية التسعير والهامش", attPct + " / 100", "مساحة التميز السعري المتاحة", attPct >= 40 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("القوة الضاغطة رقم 1", vals[topI] + " / 10", names[topI], vals[topI] >= 7 ? "bad" : "warn"));
                r.Kpis.Add(new KpiItem("القوة الضاغطة رقم 2", vals[secI] + " / 10", names[secI], vals[secI] >= 7 ? "warn" : "info"));
                r.TableTitle = "مصفوفة قوى بورتر الخمسة وخطة فك الضغط عن هامش الربح";
                r.TableHeaders = new[] { "القوة التنافسية", "درجة الضغط", "التصنيف", "الإجراء الدفاعي لبناء الخندق" };
                for (int i = 0; i < 5; i++)
                    r.TableRows.Add(new[] { names[i], vals[i] + " / 10", vals[i] >= 8 ? "خطر أحمر حرج" : (vals[i] >= 5 ? "ضغط متوسط" : "منخفض مريح"), fixes[i] });
                r.RootDiagnosis = "فك الكماشة بين «" + names[topI] + "» و«" + names[secI] + "» يبدأ بتحويل ميزتك «" + txt["unique_value"] + "» إلى معيار التزام تعاقدي لا ينافس على السعر الأرخص.";
                if (f1 >= 8) r.RedFlags.Add("اعتماد خطر على الموردين (" + f1 + "/10): أمّن مورداً بديلاً معتمداً فوراً.");
                r.ActionSteps.Add("خلال 48 ساعة (تحييد القوة الأخطر): نفّذ ضابط: «" + fixes[topI] + "».");
                r.ActionSteps.Add("خلال 14 يوماً: حوّل «" + txt["unique_value"] + "» إلى ضمان خدمة واضح يبرر فرق سعرك أمام العملاء.");
                r.ActionSteps.Add("خلال 30 يوماً: اربط أفضل 20% من عملائك بنظام إعادة طلب دوري يرفع تكلفة انتقالهم للمنافسين.");
            }
            else if (ct == "lean_canvas")
            {
                double pr = num["pilot_price_egp"], bud = num["test_budget_egp"], leads = num["outreach_leads"];
                int beC = (int)Math.Ceiling(bud / pr);
                double reqConv = (beC / leads) * 100.0;
                int expC = Math.Max(1, (int)Math.Round(leads * 0.12));
                double expRev = expC * pr, expNet = expRev - bud;
                r.HealthScore = Clamp(reqConv <= 12 ? 89 : (reqConv <= 25 ? 72 : 43), 25, 95);
                r.HealthBadge = reqConv <= 15 ? "تجربة عالية الجدوى — تتعادل من " + beC + " عملاء فقط (" + Fmt1(reqConv) + "%)" : "تتطلب تحويل " + Fmt1(reqConv) + "% للتعادل — وسّع قائمة التواصل";
                r.ExecSummary = "لاختبار حل «" + txt["simple_solution"] + "» لمشكلة «" + txt["top_problem"] + "» بميزانية " + Fmt(bud) + " ج.م وسعر " + Fmt(pr) + " ج.م، تحتاج إلى " + beC + " عملاء دافعين فقط من أصل " + Fmt(leads) + " مستهدف (" + Fmt1(reqConv) + "% تحويل) لاسترداد ميزانية التجربة بالكامل.";
                r.Kpis.Add(new KpiItem("عملاء تعادل التجربة (14 يوم)", beC + " عميل دافع", "يغطي 100% من ميزانية الـ " + Fmt(bud) + " ج.م", reqConv <= 20 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("نسبة التحويل المطلوبة للتعادل", Fmt1(reqConv) + "%", "من أصل " + Fmt(leads) + " عميل مستهدف", reqConv <= 15 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("الإيراد المتوقع عند تحويل 12%", Fmt(expRev) + " ج.م", "~" + expC + " عملاء × " + Fmt(pr) + " ج.م", "info"));
                r.Kpis.Add(new KpiItem("صافي نتيجة تجربة الـ 14 يوم", (expNet >= 0 ? "+" : "") + Fmt(expNet) + " ج.م", expNet >= 0 ? "تمويل ذاتي للتوسع!" : "وسّع قائمة العملاء المستهدفين", expNet >= 0 ? "good" : "warn"));
                r.TableTitle = "مصفوفة التحقق الرشيق (Lean Canvas Validation Gate)";
                r.TableHeaders = new[] { "بند اللوحة الرشيقة", "التوصيف المعتمد", "معيار النجاح (Go)", "حد التعديل (Pivot)" };
                r.TableRows.Add(new[] { "1. المشكلة رقم 1", txt["top_problem"], "70% يؤكدون أنها أولوية مكلفة", "مشكلة ثانوية غير عاجلة" });
                r.TableRows.Add(new[] { "2. الحل الأبسط (MVP)", txt["simple_solution"], "تشغيل أول قيمة في 72 ساعة", "تعقيد برمجي لأشهر" });
                r.TableRows.Add(new[] { "3. الميزة الخاصة", txt["unfair_edge"], "وصول مباشر للـ " + Fmt(leads) + " عميل", "اضطرار لإعلانات باردة مكلفة" });
                r.TableRows.Add(new[] { "4. بوابة التحصيل المالي", Fmt(pr) + " ج.م/عميل", "تحصيل فعلي من ≥ " + beC + " عملاء", "أقل من " + Math.Max(1, beC / 2) + " عميل دافع" });
                r.RootDiagnosis = "الدليل الحقيقي في Lean Startup ليس المجاملة بل دفع " + Fmt(pr) + " ج.م فعلياً؛ استغل «" + txt["unfair_edge"] + "» للوصول المباشر للـ " + Fmt(leads) + " عميل.";
                if (reqConv > 25) r.RedFlags.Add("قائمة التواصل صغيرة (" + Fmt(leads) + " فقط): ارفعها إلى " + Math.Max(40, beC * 8) + " عميل لخفض الضغط البيعي.");
                r.ActionSteps.Add("خلال 48 ساعة: جهّز عرض البيع المسبق لـ «" + txt["simple_solution"] + "» بـ " + Fmt(pr) + " ج.م.");
                r.ActionSteps.Add("خلال 14 يوماً: تواصل عبر «" + txt["unfair_edge"] + "» مع الـ " + Fmt(leads) + " عميل وأغلق أول " + beC + " عملاء دافعين.");
                r.ActionSteps.Add("اليوم 15: لا تجمد رأس مال ثابت إلا بعد عبور بوابة الـ " + beC + " عملاء بنجاح.");
            }
            else if (ct == "bmc")
            {
                double trg = num["target_rev_egp"], arpu = num["avg_client_rev_egp"], fc = num["fixed_cost_egp"], recP = num["recurring_share_pct"];
                int clients = (int)Math.Ceiling(trg / arpu);
                double recRev = trg * (recP / 100.0), oneRev = trg - recRev;
                double covPct = fc > 0 ? ((recRev / fc) * 100.0) : 100.0;
                double opProf = trg * 0.85 - fc, opM = (opProf / trg) * 100.0;
                r.HealthScore = Clamp((opM > 0 ? 55 : 20) + Math.Min(25, recP * 0.5) + (covPct >= 100 ? 15 : 5), 20, 96);
                r.HealthBadge = covPct >= 100 ? "نموذج مستدام — الإيراد المتكرر يغطي " + Fmt(covPct) + "% من المصاريف الثابتة!" : (opProf > 0 ? "نموذج رابح يحتاج زيادة حصة الإيراد المتكرر" : "تحذير: المصاريف الثابتة تتجاوز قدرة الإيراد!");
                r.ExecSummary = "لتحقيق " + Fmt(trg) + " ج.م/شهرياً تحتاج لخدمة " + Fmt(clients) + " عميل نشط (متوسط " + Fmt(arpu) + " ج.م). الإيراد المتكرر (" + recP + "% = " + Fmt(recRev) + " ج.م) يغطي " + Fmt(covPct) + "% من المصاريف الثابتة (" + Fmt(fc) + " ج.م)، بفائض تشغيلي مقدر " + (opProf >= 0 ? "+" : "") + Fmt(opProf) + " ج.م/شهر.";
                r.Kpis.Add(new KpiItem("عدد العملاء النشطين المطلوب", Fmt(clients) + " عميل", "لتحقيق " + Fmt(trg) + " ج.م بمتوسط " + Fmt(arpu) + " ج.م", "info"));
                r.Kpis.Add(new KpiItem("الإيراد المتكرر الشهري (MRR)", Fmt(recRev) + " ج.م/شهر", recP + "% من الإيراد الكلي", recP >= 30 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("تغطية المتكرر للمصاريف الثابتة", Fmt(covPct) + "%", "المصاريف الثابتة: " + Fmt(fc) + " ج.م/شهر", covPct >= 100 ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("الفائض التشغيلي الصافي المقدر", (opProf >= 0 ? "+" : "") + Fmt(opProf) + " ج.م", "هامش تشغيلي ~" + Fmt1(opM) + "%", opProf > 0 ? "good" : "bad"));
                r.TableTitle = "خريطة أركان نموذج العمل التجاري (BMC Financial Architecture)";
                r.TableHeaders = new[] { "ركن النموذج", "التصميم التشغيلي", "المؤشر المالي المرتبط" };
                r.TableRows.Add(new[] { "1. القيمة المحورية", txt["value_prop"], "تبرر تحصيل " + Fmt(arpu) + " ج.م/عميل" });
                r.TableRows.Add(new[] { "2. قنوات الوصول والبيع", txt["channels"], "بناء قاعدة " + Fmt(clients) + " عميل نشط" });
                r.TableRows.Add(new[] { "3. تدفقات الإيراد", txt["revenue_model"], Fmt(oneRev) + " ج.م بيع جديد + " + Fmt(recRev) + " ج.م متكرر" });
                r.TableRows.Add(new[] { "4. التكاليف والفائض", "ثابت شهري " + Fmt(fc) + " ج.م", "فائض تشغيلي " + (opProf >= 0 ? "+" : "") + Fmt(opProf) + " ج.م/شهر" });
                r.RootDiagnosis = recP < 25 ? "اعتمادك الكبير على البيعة الفردية يخلق ضغطاً أول كل شهر لتغطية الـ " + Fmt(fc) + " ج.م؛ ارفع حصة العقود/الاشتراكات المتكررة فوق 40%." : "توازن ممتاز يمنح الشركة أماناً نقدياً منذ اليوم الأول في الشهر.";
                if (opProf <= 0) r.RedFlags.Add("المصاريف الثابتة (" + Fmt(fc) + " ج.م) تلتهم الإيراد المستهدف — خفض التكلفة الثابتة أو ارفع متوسط العميل.");
                r.ActionSteps.Add("خلال 48 ساعة: أضف بند صيانة/تحديث أو توريد دوري لكل عقد في «" + txt["revenue_model"] + "».");
                r.ActionSteps.Add("خلال 14 يوماً: ركّز على أعلى قناة كفاءة في (" + txt["channels"] + ") لضم " + Math.Ceiling(clients / 4.0) + " عميل/أسبوع.");
                r.ActionSteps.Add("خلال 30 يوماً: حافظ على المصاريف الثابتة تحت سقف الإيراد المتكرر (" + Fmt(recRev) + " ج.م).");
            }
            else if (ct == "bcg")
            {
                double totInv = num["total_inventory_egp"], dead = num["dead_stock_egp"], skus = num["sku_count"], fm = num["fast_margin_pct"] / 100.0;
                double deadPct = (dead / totInv) * 100.0, actInv = totInv - dead;
                int starSkus = Math.Max(1, (int)Math.Round(skus * 0.20));
                double freed = dead * 0.78, profReinv = freed * fm * 4.0;
                r.HealthScore = Clamp(92 - deadPct * 1.6, 20, 94);
                r.HealthBadge = deadPct >= 25 ? "⚠️ تجميد سيولة مرتفع (" + Fmt1(deadPct) + "% من مخزنك رواكد!)" : "تحرير سيولة فورية +" + Fmt(freed) + " ج.م وإعادة تدويرها";
                r.ExecSummary = "من مخزونك البالغ " + Fmt(totInv) + " ج.م (" + Fmt(skus) + " صنف)، هناك " + Fmt(dead) + " ج.م (" + Fmt1(deadPct) + "%) مجمدة في بضاعة راكدة. تصفيتها بعروض دمج يحرر ~" + Fmt(freed) + " ج.م كاش، وضخها في «" + txt["star_item"] + "» (هامش " + num["fast_margin_pct"] + "%) يولّد +" + Fmt(profReinv) + " ج.م أرباحاً في 4 دورات!";
                r.Kpis.Add(new KpiItem("نسبة السيولة المجمدة في الرواكد", Fmt1(deadPct) + "%", Fmt(dead) + " من " + Fmt(totInv) + " ج.م (الآمن ≤ 10%)", deadPct <= 12 ? "good" : (deadPct <= 25 ? "warn" : "bad")));
                r.Kpis.Add(new KpiItem("الكاش القابل للتحرير (21 يوم)", "+" + Fmt(freed) + " ج.م", "عبر باقات الدمج والتصفية السريعة", "good"));
                r.Kpis.Add(new KpiItem("أرباح إعادة تدوير الكاش (4 دورات)", "+" + Fmt(profReinv) + " ج.م", "عند ضخه في الأصناف النجمية سريعة الدوران", "good"));
                r.Kpis.Add(new KpiItem("تركيز باريتو للأصناف (20%)", "~" + Fmt(starSkus) + " صنف نجمي", "يقود 80% من سيولة المبيعات اليومية", "info"));
                r.TableTitle = "مصفوفة BCG لمحفظة المخزون وقرار السيولة";
                r.TableHeaders = new[] { "مربع BCG", "التمثيل في مخزنك", "قيمة المخزون", "القرار المالي والتشغيلي الفوري" };
                r.TableRows.Add(new[] { "1. النجوم وأبقار الكاش", txt["star_item"] + " (~" + starSkus + " صنف)", Fmt(actInv * 0.70) + " ج.م", "منع نفاد الرصيد وضخ الكاش المحرر فيها" });
                r.TableRows.Add(new[] { "2. علامات الاستفهام", "أصناف متوسطة الحركة", Fmt(actInv * 0.30) + " ج.م", "شراء على قدر السحب الفعلي فقط" });
                r.TableRows.Add(new[] { "3. الرواكد (Dogs > 60 يوم)", "بضاعة متوقفة الدوران", Fmt(dead) + " ج.م", "حظر إعادة الشراء + تصفية لتحرير " + Fmt(freed) + " ج.م" });
                r.RootDiagnosis = "الربح الحقيقي يُقاس بـ (هامش الصنف × عدد دوراته في السنة)؛ تجميد " + Fmt(dead) + " ج.م في الرواكد يحرمك من بيعات يومية مؤكدة في «" + txt["star_item"] + "».";
                if (deadPct > 20) r.RedFlags.Add("أكثر من 20% من رأس مالك المخزني متوقف عن الدوران — أوقف فوراً شراء أي صنف بطيء مهما كان خصم المورد.");
                r.ActionSteps.Add("خلال 48 ساعة: اجرد قائمة الرواكد (> 60 يوماً) بقيمة الـ " + Fmt(dead) + " ج.م وامنع إعادة شرائها.");
                r.ActionSteps.Add("خلال 14 يوماً: ادمج الرواكد في عروض مجمعة لتحرير +" + Fmt(freed) + " ج.م كاش.");
                r.ActionSteps.Add("خلال 30 يوماً: ضخ الكاش المحرر في الـ " + starSkus + " صنف الأسرع دوراناً لجني +" + Fmt(profReinv) + " ج.م.");
            }
            else if (ct == "raci")
            {
                double wkConf = num["weekly_conflicts"], yrConf = wkConf * 52.0, hrsLost = wkConf * 1.5 * 4.33;
                r.HealthScore = Clamp(92 - wkConf * 7.5, 20, 94);
                r.HealthBadge = wkConf >= 4 ? "تداخل صلاحيات متكرر (" + Fmt(wkConf) + "/أسبوع) يتطلب فصل R عن A" : "هيكل مسؤوليات منضبط قابل للأتمتة";
                r.ExecSummary = "في عملية «" + txt["core_process"] + "»، يتكرر التداخل حالياً " + Fmt(wkConf) + " مرات أسبوعياً (" + Fmt(yrConf) + " واقعة سنوياً تستنزف ~" + Fmt(hrsLost) + " ساعة مراجعة وإحراج شهرياً). تثبيت مصفوفة R-A-C-I أدناه يفصل التنفيذ عن الاعتماد النهائي.";
                r.Kpis.Add(new KpiItem("وقائع التداخل الأسبوعية", Fmt(wkConf) + " واقعة/أسبوع", Fmt(yrConf) + " احتكاك تشغيلي سنوياً", wkConf > 2 ? "bad" : "good"));
                r.Kpis.Add(new KpiItem("وقت الإدارة المهدر في المراجعة", "~" + Fmt(hrsLost) + " ساعة/شهر", "وقت ضائع في فض الاشتباك الشفهي", hrsLost > 15 ? "warn" : "info"));
                r.Kpis.Add(new KpiItem("صاحب المحاسبة النهائي (A)", "شخص واحد فقط", txt["owner_role"], "good"));
                r.Kpis.Add(new KpiItem("مستهدف خفض الأخطاء بالحوكمة", "-85% تضارب", "بتحويل المراجعة لتقرير رقمي محايد", "good"));
                r.TableTitle = "مصفوفة الحوكمة الكاملة (R-A-C-I) عبر مراحل: " + txt["core_process"];
                r.TableHeaders = new[] { "المرحلة التشغيلية", "المنفّذ (R)", "المحاسَب الوحيد (A)", "يُستشار فنياً (C)", "يُبلّغ بالتقرير (I)" };
                r.TableRows.Add(new[] { "1. إصدار الطلب / الصرف اليومي", txt["doer_role"], txt["owner_role"], "— (إجراء قياسي)", txt["informed_role"] });
                r.TableRows.Add(new[] { "2. التسجيل وحفظ المستندات", txt["doer_role"], txt["owner_role"], txt["consulted_role"], "—" });
                r.TableRows.Add(new[] { "3. معالجة الفروق والاستثناءات", txt["consulted_role"], txt["owner_role"], txt["doer_role"], txt["informed_role"] });
                r.TableRows.Add(new[] { "4. تقفيل اليومية واعتماد التقرير", txt["consulted_role"], txt["owner_role"], "—", txt["informed_role"] });
                r.RootDiagnosis = "قاعدة RACI الصارمة: إذا وُجد شخصان في خانة (A) فلا أحد مسؤول! ينتهي الإحراج العائلي والمهني عندما ينفذ (" + txt["doer_role"] + ") ويراجع (" + txt["consulted_role"] + ") ويعتمد (" + txt["owner_role"] + ") وحده.";
                if (txt["doer_role"].Trim() == txt["owner_role"].Trim()) r.RedFlags.Add("تنبيه رقابي: تجنب جمع المنفذ اليومي (R) والمراقب المعتمد (A) في نفس الشخص على المخزن أو الخزنة.");
                r.ActionSteps.Add("خلال 48 ساعة: اعتمد جدول R-A-C-I أعلاه رسمياً وامنع توجيه أوامر شفهية متضاربة لـ (" + txt["doer_role"] + ").");
                r.ActionSteps.Add("خلال 14 يوماً: افصل صلاحية الإدخال اليومي عن صلاحية تعديل الأسعار أو إلغاء الحركات لتكون بيد (" + txt["owner_role"] + ") حصراً.");
                r.ActionSteps.Add("خلال 30 يوماً: استبدل العتاب الشخصي بتقرير تقفيل يومي آلي يصل لـ (" + txt["owner_role"] + ") و(" + txt["informed_role"] + ").");
            }
            else if (ct == "risk_matrix")
            {
                int l = (int)Math.Round(num["likelihood_1_5"]), im = (int)Math.Round(num["impact_1_5"]), sc = l * im;
                double loss = num["loss_if_hit_egp"], mit = num["mitigation_cost_egp"];
                double[] freqs = { 0.2, 0.2, 0.6, 1.5, 4.0, 10.0 };
                double evYr = freqs[Math.Min(5, Math.Max(1, l))], emvYr = loss * evYr;
                double resLoss = emvYr * 0.10, netSave = (emvYr - resLoss) - mit;
                r.HealthScore = Clamp(96 - sc * 3.1, 15, 95);
                string tier = sc >= 15 ? "خطر أحمر حرج (أولوية قصوى)" : (sc >= 8 ? "خطر برتقالي متوسط" : "خطر أخضر منخفض");
                r.HealthBadge = tier + " — درجة الخطورة " + sc + "/25";
                r.ExecSummary = "الخطر «" + txt["risk_name"] + "» يسجل درجة (" + sc + "/25 — " + tier + "). القيمة المالية المتوقعة للخسارة سنوياً (EMV) تبلغ " + Fmt(emvYr) + " ج.م (~" + evYr + " واقعة/سنة × " + Fmt(loss) + " ج.م)، بينما تكلفة الوقاية (" + Fmt(mit) + " ج.م) توفر صافي +" + Fmt(Math.Max(0, netSave)) + " ج.م سنوياً.";
                r.Kpis.Add(new KpiItem("درجة الخطورة المركبة (5×5)", sc + " / 25", "الاحتمال " + l + "/5 × الأثر " + im + "/5", sc >= 15 ? "bad" : (sc >= 8 ? "warn" : "good")));
                r.Kpis.Add(new KpiItem("الخسارة السنوية المتوقعة (EMV)", Fmt(emvYr) + " ج.م/سنة", "~" + evYr + " واقعة/سنة × " + Fmt(loss) + " ج.م", "bad"));
                r.Kpis.Add(new KpiItem("تكلفة الحل الوقائي الجذري", Fmt(mit) + " ج.م", mit <= loss ? "أقل من خسارة واقعة واحدة فقط!" : "استثمار حماية الاستمرارية", mit <= emvYr ? "good" : "warn"));
                r.Kpis.Add(new KpiItem("صافي الوفر الوقائي أول سنة", (netSave >= 0 ? "+" : "") + Fmt(netSave) + " ج.م", "بعد خفض احتمال الخسارة 90%", netSave >= 0 ? "good" : "info"));
                r.TableTitle = "جدول التقييم الكمي للمخاطر وجدوى الوقاية (ISO 31000 & EMV)";
                r.TableHeaders = new[] { "السيناريو", "التكرار السنوي", "الخسارة المتوقعة", "تكلفة الوقاية", "إجمالي العبء المالي" };
                r.TableRows.Add(new[] { "1. ترك الخطر مكشوفاً", "~" + evYr + " مرة/سنة", Fmt(emvYr) + " ج.م", "0 ج.م", Fmt(emvYr) + " ج.م خسارة وتوقف" });
                r.TableRows.Add(new[] { "2. تفعيل الدرع الوقائي (-90% خطر)", "مؤمّن ببديل فوري", Fmt(resLoss) + " ج.م", Fmt(mit) + " ج.م", Fmt(resLoss + mit) + " ج.م (وفر +" + Fmt(Math.Max(0, netSave)) + ")" });
                r.RootDiagnosis = "بدرجة خطورة (" + sc + "/25)، تكلفة الوقاية (" + Fmt(mit) + " ج.م) تحميك من شلل التشغيل وخسارة " + Fmt(emvYr) + " ج.م متوقعة سنوياً.";
                if (sc >= 15) r.RedFlags.Add("إنذار استمرارية أعمال: خطر ≥ 15/25 يجب تأمين بديله الأوفلاين والنسخ الاحتياطي خلال 48 ساعة.");
                r.ActionSteps.Add("خلال 48 ساعة: فعّل نسخاً احتياطياً مشفراً خارج الجهاز ومسار تشغيل Offline-First ضد «" + txt["risk_name"] + "».");
                r.ActionSteps.Add("خلال 14 يوماً: نفّذ الحل الوقائي بتكلفة " + Fmt(mit) + " ج.م واختبره بمحاكاة عطل حقيقية.");
                r.ActionSteps.Add("خلال 30 يوماً: درّب بديلاً ثانياً وعلّق بروتوكول الطوارئ المكتوب بجوار نقطة التشغيل.");
            }
            else if (ct == "operations_plan")
            {
                double pos = num["pos_count"], invDay = num["daily_invoices"], hrsDay = num["hours_wasted_day"], hrCost = num["hourly_cost_egp"], shrink = num["monthly_shrinkage_egp"];
                double totInvsMo = pos * invDay * 26.0, wastedHrsMo = pos * hrsDay * 26.0;
                double laborWaste = wastedHrsMo * hrCost, totBleedMo = laborWaste + shrink, yrBleed = totBleedMo * 12.0, recYr = yrBleed * 0.88;
                r.HealthScore = Clamp(90 - hrsDay * 9 - Math.Min(35, shrink / 250.0), 18, 93);
                r.HealthBadge = "هدر تشغيلي ونقدي " + Fmt(totBleedMo) + " ج.م/شهر (" + Fmt(yrBleed) + " ج.م/سنة)";
                r.ExecSummary = "عبر " + Fmt(pos) + " نقطة بيع تصدر " + Fmt(totInvsMo) + " فاتورة شهرياً، يستنزف التقفيل والجرد اليدوي " + Fmt(wastedHrsMo) + " ساعة/شهر بتكلفة " + Fmt(laborWaste) + " ج.م + عجز جرد " + Fmt(shrink) + " ج.م/شهر — بنزيف سنوي " + Fmt(yrBleed) + " ج.م يمكن استرداد +" + Fmt(recYr) + " ج.م منه.";
                r.Kpis.Add(new KpiItem("حجم الفواتير الشهري", Fmt(totInvsMo) + " فاتورة/شهر", Fmt(pos) + " فرع × " + Fmt(invDay) + " فاتورة/يوم", "info"));
                r.Kpis.Add(new KpiItem("الوقت المهدر في التقفيل اليدوي", Fmt(wastedHrsMo) + " ساعة/شهر", "تكلفة وقت عمل: " + Fmt(laborWaste) + " ج.م/شهر", wastedHrsMo > 30 ? "warn" : "info"));
                r.Kpis.Add(new KpiItem("إجمالي النزيف الشهري (وقت + عجز)", Fmt(totBleedMo) + " ج.م/شهر", "يشمل " + Fmt(shrink) + " ج.م فروق درج ومخزن", totBleedMo > 3000 ? "bad" : "warn"));
                r.Kpis.Add(new KpiItem("الوفر السنوي المسترد بالأتمتة", "+" + Fmt(recYr) + " ج.م/سنة", "تقفيل وردية في 3 دقائق وبسرعة 0ms أوفلاين", "good"));
                r.TableTitle = "مقارنة الكفاءة: التشغيل اليدوي مقابل نقاط بيع ومخازن Offline-First";
                r.TableHeaders = new[] { "مؤشر الأداء", "الوضع اليدوي الحالي", "بعد التحول لباركود أوفلاين 0ms", "الوفر المحقق" };
                r.TableRows.Add(new[] { "زمن تقفيل الوردية والدرج", hrsDay + " ساعة/يوم للفرع", "أقل من 5 دقائق آلياً", "وفر " + Fmt(wastedHrsMo * 0.9) + " ساعة/شهر" });
                r.TableRows.Add(new[] { "تكلفة الوقت المهدر", Fmt(laborWaste) + " ج.م/شهر", Fmt(laborWaste * 0.1) + " ج.م/شهر", "+" + Fmt(laborWaste * 0.9) + " ج.م/شهر" });
                r.TableRows.Add(new[] { "فروق الدرج وعجز الجرد", Fmt(shrink) + " ج.م/شهر", Fmt(shrink * 0.15) + " ج.م/شهر", "+" + Fmt(shrink * 0.85) + " ج.م/شهر" });
                r.RootDiagnosis = "إصدار " + Fmt(totInvsMo) + " فاتورة شهرياً يدوياً يجعل عجز الـ " + Fmt(shrink) + " ج.م حتمياً؛ نظام الكاشير الأوفلاين يسترد تكلفته خلال أسابيع من وقف هذا النزيف.";
                if (shrink > 2000) r.RedFlags.Add("فروق درج ومخزن مرتفعة (" + Fmt(shrink) + " ج.م/شهر): اربط كل فاتورة بخصم مخزني لحظي وصلاحية كاشير مستقلة.");
                r.ActionSteps.Add("خلال 48 ساعة: افصل عهدة درج كل وردية باسم مستخدم مستقل واستلام رسمي.");
                r.ActionSteps.Add("خلال 14 يوماً: كوّد بالباركود أهم 20% من الأصناف التي تصنع 80% من الفواتير اليومية.");
                r.ActionSteps.Add("خلال 30 يوماً: عمّم نظام نقاط بيع Offline-First عبر الـ " + Fmt(pos) + " فرع لاسترداد +" + Fmt(recYr) + " ج.م سنوياً.");
            }
            else if (ct == "gantt")
            {
                int wks = (int)Math.Round(num["weeks_avail"]), totDays = wks * 7, team = (int)Math.Round(num["team_count"]);
                double delayCost = num["weekly_delay_cost_egp"], totHrs = wks * team * 36.0;
                int p1 = Math.Max(2, (int)Math.Round(totDays * 0.25)), p2 = Math.Max(3, (int)Math.Round(totDays * 0.40)), p3 = Math.Max(2, totDays - p1 - p2);
                r.HealthScore = Clamp(wks <= 4 ? 88 : (wks <= 8 ? 75 : 54), 35, 95);
                r.HealthBadge = "خطة المسار الحرج جاهزة للإطلاق خلال " + totDays + " يوماً (" + wks + " أسابيع)";
                r.ExecSummary = "لإطلاق «" + txt["launch_what"] + "» خلال " + wks + " أسابيع (" + totDays + " يوماً) بطاقة " + Fmt(totHrs) + " ساعة عمل (" + team + " فرد)، تم تقسيم المسار الحرج إلى 3 بوابات صارمة مع تحييد عنق الزجاجة «" + txt["bottleneck"] + "»؛ علماً بأن كل شهر تأخير يكلف " + Fmt(delayCost * 4) + " ج.م!";
                r.Kpis.Add(new KpiItem("نافذة الإطلاق المستهدفة", wks + " أسابيع (" + totDays + " يوم)", "3 بوابات تسليم غير قابلة للتأجيل", "good"));
                r.Kpis.Add(new KpiItem("ساعات التنفيذ المتاحة", Fmt(totHrs) + " ساعة عمل", team + " أفراد × 36 ساعة تركيز/أسبوع", "info"));
                r.Kpis.Add(new KpiItem("تكلفة التأخير (Cost of Delay)", Fmt(delayCost) + " ج.م/أسبوع", "تأجيل شهر = خسارة " + Fmt(delayCost * 4) + " ج.م", delayCost > 0 ? "warn" : "info"));
                r.Kpis.Add(new KpiItem("قاعدة نطاق الإطلاق (80/20)", "أهم 20% فقط للإطلاق", "لكسر عنق الزجاجة وبدء التحصيل", "good"));
                r.TableTitle = "مخطط جانت الزمني للمسار الحرج (Critical-Path Gantt Milestones)";
                r.TableHeaders = new[] { "المرحلة", "الأيام", "الساعات", "المهمة الحرجة", "بوابة القبول (Gate)" };
                r.TableRows.Add(new[] { "1. التأسيس وكسر العائق", "يوم 1–" + p1, Fmt(totHrs * 0.25) + " س", "تطبيق 80/20 لتجاوز: " + txt["bottleneck"], "تجهيز أهم 20% من البيانات الأساسية" });
                r.TableRows.Add(new[] { "2. التشغيل التجريبي", "يوم " + (p1 + 1) + "–" + (p1 + p2), Fmt(totHrs * 0.45) + " س", "تشغيل النواة لـ: " + txt["launch_what"], "إتمام 10 عمليات حقيقية بلا أخطاء" });
                r.TableRows.Add(new[] { "3. الإطلاق الحي والتحصيل", "يوم " + (p1 + p2 + 1) + "–" + totDays, Fmt(totHrs * 0.30) + " س", "تدريب الفريق وفتح البيع الرسمي", "تحصيل أول إيراد حي وتقفيل أول يوم" });
                r.RootDiagnosis = "تأجيل الإطلاق سببه كمالية «" + txt["bottleneck"] + "»؛ الإطلاق بـ 80% من القيمة في موعد الـ " + wks + " أسابيع يحمي الـ " + Fmt(delayCost) + " ج.م/أسبوع ثم تُستكمل الكماليات والنظام يعمل.";
                if (wks > 6) r.RedFlags.Add("مدة إطلاق طويلة (" + wks + " أسابيع): أطلق نسخة مصغرة حيّة بنهاية الأسبوع الثاني للحفاظ على الزخم.");
                r.ActionSteps.Add("خلال 48 ساعة: جمّد أي طلبات كمالية وابدأ المرحلة 1 لكسر «" + txt["bottleneck"] + "» بأهم 20% فقط.");
                r.ActionSteps.Add("عند اليوم " + (p1 + p2) + ": نفّذ اختبار تشغيل حي مع الـ " + team + " أفراد.");
                r.ActionSteps.Add("عند اليوم " + totDays + ": أطلق رسمياً في الموعد لحماية الـ " + Fmt(delayCost) + " ج.م/أسبوع.");
            }
            else
            {
                // balanced_scorecard
                double s1 = num["fin_score"], s2 = num["cust_score"], s3 = num["ops_score"], s4 = num["team_score"], fHrs = num["founder_hours_day"];
                int totPct = (int)Math.Round(((s1 + s2 + s3 + s4) / 40.0) * 100.0);
                string[] pNames = { "المحور المالي (الربح والسيولة)", "محور العملاء (الرد والاحتفاظ)", "محور العمليات (المخزن والهالك)", "محور السيستم والفريق (الاستقلال عن المؤسس)" };
                double[] pVals = { s1, s2, s3, s4 };
                string[] pActs = {
                    "ربط الفواتير والمصروفات والمخزن بتقرير صافي ربح يومي لحظي",
                    "أتمتة الرد الأول < 10 ثوانٍ وجدولة متابعة إعادة الشراء",
                    "ضبط المخزن وأوامر التشغيل بالباركود والمعايير المكتوبة",
                    "تحويل مهام المؤسس اليومية لإجراءات SOPs وصلاحيات نظام"
                };
                int minI = 0, maxI = 0;
                for (int i = 1; i < 4; i++) { if (pVals[i] < pVals[minI]) minI = i; if (pVals[i] > pVals[maxI]) maxI = i; }
                double exHrsWk = Math.Max(0, (fHrs - 6.0) * 6.0);
                r.HealthScore = Clamp(totPct - (fHrs > 11 ? 6 : 0), 15, 96);
                r.HealthBadge = totPct >= 75 ? "مؤسسة صحية قابلة للتوسع (" + totPct + "%)" : "مؤشر صحة الشركة " + totPct + "% — مقيدة بـ: " + pNames[minI];
                r.ExecSummary = "سجّلت شركتك مؤشر أداء متوازن " + totPct + "/100. نقطة قوتك الأبرز هي «" + pNames[maxI] + "» (" + pVals[maxI] + "/10)، بينما عنق الزجاجة الذي يحبس النمو ويجبر المؤسس على العمل " + fHrs + " ساعة يومياً هو «" + pNames[minI] + "» (" + pVals[minI] + "/10).";
                r.Kpis.Add(new KpiItem("مؤشر صحة الشركة العام", totPct + " / 100", "المعيار الآمن قبل فتح فرع جديد ≥ 75%", totPct >= 75 ? "good" : (totPct >= 50 ? "warn" : "bad")));
                r.Kpis.Add(new KpiItem("الحلقة الأضعف (عنق الزجاجة)", pVals[minI] + " / 10", pNames[minI], pVals[minI] <= 4 ? "bad" : "warn"));
                r.Kpis.Add(new KpiItem("استنزاف وقت المؤسس يومياً", fHrs + " ساعة/يوم", exHrsWk > 0 ? Fmt(exHrsWk) + " ساعة/أسبوع قابلة للتفويض والأتمتة" : "وقت قيادي صحي", fHrs <= 8 ? "good" : "bad"));
                r.Kpis.Add(new KpiItem("المؤشر المستهدف خلال 60 يوماً", Math.Min(96, totPct + 20) + " / 100", "برفع أضعف محورين +3 درجات", "good"));
                r.TableTitle = "مصفوفة بطاقة الأداء المتوازن (Kaplan & Norton 4-Pillar Scorecard)";
                r.TableHeaders = new[] { "المحور المؤسسي (25%)", "الدرجة الحالية", "الفجوة عن 8/10", "الأولوية", "الإجراء التصحيحي" };
                for (int i = 0; i < 4; i++)
                    r.TableRows.Add(new[] { pNames[i], pVals[i] + " / 10", pVals[i] >= 8 ? "محقق ✓" : "-" + Fmt1(8.0 - pVals[i]), i == minI ? "أولوية #1 🔴" : (pVals[i] < 6 ? "أولوية #2 🟡" : "مستقر 🟢"), pActs[i] });
                r.RootDiagnosis = "في مدرسة (E-Myth)، تسجيل " + s4 + "/10 في محور السيستم مع عمل المؤسس " + fHrs + " ساعة يومياً يعني أن الشركة معتمدة على شخص واحد؛ رفع «" + pNames[minI] + "» يحرر ~" + Fmt(Math.Max(6, exHrsWk * 0.6)) + " ساعة أسبوعياً لقيادة النمو.";
                if (s4 <= 4 && fHrs >= 10) r.RedFlags.Add("خطر الاعتماد على المؤسس (Key-Person Risk): توثيق وأتمتة التشغيل اليومي يسبق أي توسع جديد.");
                r.ActionSteps.Add("خلال 48 ساعة: ابدأ تنفيذ إجراء المحور الأضعف: «" + pActs[minI] + "».");
                r.ActionSteps.Add("خلال 14 يوماً: حوّل أكثر 3 مهام روتينية تستهلك الـ " + fHrs + " ساعة يومياً إلى سيستم أو إجراء مفوض.");
                r.ActionSteps.Add("خلال 30 يوماً: أعد قياس البطاقة للوصول بالمؤشر العام فوق " + Math.Min(95, totPct + 18) + "%.");
            }

            r.TierLevel = r.HealthScore >= 78 ? "excellent" : (r.HealthScore >= 58 ? "good" : (r.HealthScore >= 38 ? "warning" : "critical"));

            var sb = new StringBuilder();
            sb.AppendLine("[التقرير الاستشاري التنفيذي: " + r.ToolTitleAr + " | مرجع " + r.RefCode + "]");
            sb.AppendLine("• المنهجية: " + r.Methodology);
            sb.AppendLine("• مؤشر الصحة والجاهزية: " + r.HealthScore + "/100 (" + r.HealthBadge + ")");
            sb.AppendLine("• الملخص التنفيذي: " + r.ExecSummary);
            sb.AppendLine("• المؤشرات القياسية:");
            foreach (var k in r.Kpis) sb.AppendLine("  - " + k.Label + ": " + k.Value + " (" + k.Sub + ")");
            if (r.RedFlags.Count > 0)
            {
                sb.AppendLine("• التحذيرات الحرجة:");
                foreach (var fl in r.RedFlags) sb.AppendLine("  - " + fl);
            }
            sb.AppendLine("• التشخيص الجذري: " + r.RootDiagnosis);
            sb.AppendLine("• خارطة الطريق التنفيذية:");
            for (int i = 0; i < r.ActionSteps.Count; i++) sb.AppendLine("  " + (i + 1) + ") " + r.ActionSteps[i]);
            r.PlainSummaryForAbkrino = sb.ToString();
            return r;
        }
    }


    public class MainWindow : Window
    {
        private readonly ToolDef[] _tools;
        private ToolDef _currentTool;
        private DiagnosticReport _latestReport;
        private readonly Dictionary<string, TextBox> _inputBoxes = new Dictionary<string, TextBox>();
        private readonly List<Border> _sidebarCards = new List<Border>();

        private TextBlock _lblToolBadge;
        private TextBlock _lblToolTitle;
        private TextBlock _lblHowToUse;
        private TextBlock _lblWhenToUse;
        private TextBlock _lblExample;
        private StackPanel _fieldsHost;
        private Border _validationBanner;
        private StackPanel _validationListHost;

        private Border _reportPanel;
        private TextBlock _lblReportRef;
        private TextBlock _lblReportMeth;
        private Border _scoreBadgeBox;
        private TextBlock _lblReportScore;
        private TextBlock _lblReportBadge;
        private TextBlock _lblExecSummary;
        private Grid _reportKpisGrid;
        private TextBlock _lblTableTitle;
        private StackPanel _reportTableHost;
        private Border _redFlagsBox;
        private StackPanel _redFlagsHost;
        private TextBlock _lblReportDiag;
        private StackPanel _reportStepsHost;
        private TextBlock _statusText;
        private ScrollViewer _mainScroll;

        public MainWindow(ToolDef[] tools)
        {
            _tools = tools;
            Title = "برنامج عبقرينو للتحليل الاستراتيجي والتشغيل والماليات — ABKRINO Offline-First .EXE Suite v1.1.0";
            Width = 1320;
            Height = 860;
            MinWidth = 980;
            MinHeight = 680;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FlowDirection = FlowDirection.RightToLeft;
            Background = Palette.BgDeep;
            FontFamily = new FontFamily("Segoe UI, Tahoma, Arial");

            try
            {
                var exePath = Process.GetCurrentProcess().MainModule.FileName;
                Icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(
                    System.Drawing.Icon.ExtractAssociatedIcon(exePath).Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
            catch { }

            BuildLayout();
            SelectTool(0, true);
        }

        private void BuildLayout()
        {
            var root = new Grid { Background = Palette.BgDeep };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // 1. Header
            var header = new Border
            {
                Background = Palette.BgSidebar,
                BorderBrush = Palette.BorderSubtle,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(22, 13, 22, 13)
            };
            var hGrid = new Grid();
            hGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var titleStack = new StackPanel();
            var pillRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            pillRow.Children.Add(MakePill("⚡ 100% OFFLINE-FIRST • بدون كارت فكة", Palette.AccentSoft, Palette.Accent));
            pillRow.Children.Add(MakePill("إصدار استشاري v1.1.0 • " + _tools.Length + " أداة متخصصة", Palette.BgCard, Palette.Teal));
            titleStack.Children.Add(pillRow);
            titleStack.Children.Add(new TextBlock { Text = "برنامج عبقرينو للتحليل الاستراتيجي والتشغيل والماليات", FontSize = 20, FontWeight = FontWeights.Bold, Foreground = Palette.TextPrimary });
            titleStack.Children.Add(new TextBlock { Text = "15 أداة مالية وتشغيلية واستراتيجية دقيقة: نقطة التعادل • ROI • التدفقات النقدية • TOWS/SWOT • PESTEL • Porter 5 • RACI • المخاطر", FontSize = 12, Foreground = Palette.TextSecondary, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(titleStack, 0);
            hGrid.Children.Add(titleStack);

            var brandBtn = MakeActionButton("🌐 متجر أنظمة ABKRINO", Palette.BgCardElevated, Palette.TextPrimary, (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo("https://www.abkrino.app/store.html?tab=free") { UseShellExecute = true }); } catch { }
            });
            brandBtn.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(brandBtn, 1);
            hGrid.Children.Add(brandBtn);
            header.Child = hGrid;
            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // 2. Body
            var body = new Grid();
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(325) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var sideBorder = new Border { Background = Palette.BgSidebar, BorderBrush = Palette.BorderSubtle, BorderThickness = new Thickness(0, 0, 1, 0), Padding = new Thickness(14) };
            var sideScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var sideStack = new StackPanel();
            sideStack.Children.Add(new TextBlock { Text = "اختر الأداة التشخيصية (" + _tools.Length + "):", FontSize = 13, FontWeight = FontWeights.Bold, Foreground = Palette.TextSecondary, Margin = new Thickness(4, 2, 4, 10) });

            for (int i = 0; i < _tools.Length; i++)
            {
                int idx = i;
                var t = _tools[i];
                var card = new Border { Background = Palette.BgCard, BorderBrush = Palette.BorderSubtle, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 0, 0, 8), Cursor = Cursors.Hand };
                var cs = new StackPanel();
                cs.Children.Add(new TextBlock { Text = (i + 1) + ". " + t.TitleAr, FontSize = 13.2, FontWeight = FontWeights.Bold, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap });
                cs.Children.Add(new TextBlock { Text = "✦ " + t.Badge, FontSize = 11.2, Foreground = Palette.Accent, Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap });
                card.Child = cs;
                card.MouseLeftButtonUp += (s, e) => SelectTool(idx, false);
                _sidebarCards.Add(card);
                sideStack.Children.Add(card);
            }
            sideScroll.Content = sideStack;
            sideBorder.Child = sideScroll;
            Grid.SetColumn(sideBorder, 0);
            body.Children.Add(sideBorder);

            // Main Workspace
            _mainScroll = new ScrollViewer { Background = Palette.BgDeep, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(16, 10, 16, 18) };
            var wsStack = new StackPanel { Margin = new Thickness(14, 8, 14, 18) };

            _lblToolBadge = new TextBlock { FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Palette.Accent, Margin = new Thickness(0, 0, 0, 3) };
            _lblToolTitle = new TextBlock { FontSize = 21, FontWeight = FontWeights.Bold, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12) };
            wsStack.Children.Add(_lblToolBadge);
            wsStack.Children.Add(_lblToolTitle);

            // Guide Card
            var guideCard = new Border { Background = Palette.BgCard, BorderBrush = Palette.BorderSubtle, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 13, 16, 13), Margin = new Thickness(0, 0, 0, 14) };
            var gStack = new StackPanel();
            gStack.Children.Add(new TextBlock { Text = "📘 دليل فهم واستخدام الأداة قبل الإدخال (بالمصري الدغري):", FontSize = 14, FontWeight = FontWeights.Bold, Foreground = Palette.Teal, Margin = new Thickness(0, 0, 0, 9) });
            var gGrid = new Grid();
            gGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _lblHowToUse = new TextBlock { FontSize = 12.2, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, LineHeight = 19 };
            _lblWhenToUse = new TextBlock { FontSize = 12.2, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, LineHeight = 19 };
            _lblExample = new TextBlock { FontSize = 12.2, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, LineHeight = 19 };
            var b1 = MakeGuideSubBox("🛠️ بتستخدم إزاي؟", _lblHowToUse);
            var b2 = MakeGuideSubBox("🎯 بتستخدم في إيه وأمتى؟", _lblWhenToUse);
            var b3 = MakeGuideSubBox("💡 مثال عملي سريع من السوق:", _lblExample);
            Grid.SetColumn(b1, 0); Grid.SetColumn(b2, 1); Grid.SetColumn(b3, 2);
            gGrid.Children.Add(b1); gGrid.Children.Add(b2); gGrid.Children.Add(b3);
            gStack.Children.Add(gGrid);
            guideCard.Child = gStack;
            wsStack.Children.Add(guideCard);

            // Input Card with Validation & Clear/Sample buttons
            var inputCard = new Border { Background = Palette.BgCard, BorderBrush = Palette.BorderSubtle, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 0, 14) };
            var inStack = new StackPanel();
            var inHeader = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            inHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            inHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            inHeader.Children.Add(new TextBlock { Text = "✍️ أدخل بيانات وأرقام نشاطك الحقيقية (فحص صارم للمدخلات — عربي وإنجليزي):", FontSize = 14, FontWeight = FontWeights.Bold, Foreground = Palette.TextPrimary, VerticalAlignment = VerticalAlignment.Center });

            var btnGroup = new StackPanel { Orientation = Orientation.Horizontal };
            var btnClear = MakeActionButton("🗑️ مسح الخانات لبياناتي", Palette.BgInput, Palette.TextSecondary, (s, e) => ClearInputs());
            btnClear.Margin = new Thickness(0, 0, 8, 0);
            var btnSample = MakeActionButton("⚡ تعبئة مثال عملي", Palette.BgCardElevated, Palette.Amber, (s, e) => FillSampleInputs());
            btnGroup.Children.Add(btnClear);
            btnGroup.Children.Add(btnSample);
            Grid.SetColumn(btnGroup, 1);
            inHeader.Children.Add(btnGroup);
            inStack.Children.Add(inHeader);

            _fieldsHost = new StackPanel();
            inStack.Children.Add(_fieldsHost);

            // Validation Error Banner
            _validationBanner = new Border
            {
                Background = Palette.BgRedSoft,
                BorderBrush = Palette.Red,
                BorderThickness = new Thickness(1.4),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(13, 10, 13, 10),
                Margin = new Thickness(0, 6, 0, 6),
                Visibility = Visibility.Collapsed
            };
            var vStack = new StackPanel();
            vStack.Children.Add(new TextBlock { Text = "⚠️ تنبيه دقة المدخلات — يرجى تصحيح الخانات المحددة باللون الأحمر قبل إصدار التقرير:", FontSize = 13, FontWeight = FontWeights.Bold, Foreground = Palette.Red, Margin = new Thickness(0, 0, 0, 5) });
            _validationListHost = new StackPanel();
            vStack.Children.Add(_validationListHost);
            _validationBanner.Child = vStack;
            inStack.Children.Add(_validationBanner);

            var btnCalc = MakeActionButton("📊 افحص المدخلات وطلّع التقرير الاستشاري التنفيذي الآن", Palette.Teal, Palette.TextDark, (s, e) => RunCalculation());
            btnCalc.FontSize = 14.5;
            btnCalc.Padding = new Thickness(18, 11, 18, 11);
            btnCalc.Margin = new Thickness(0, 6, 0, 0);
            btnCalc.HorizontalAlignment = HorizontalAlignment.Stretch;
            inStack.Children.Add(btnCalc);

            inputCard.Child = inStack;
            wsStack.Children.Add(inputCard);

            // =================================================================
            // EXECUTIVE CONSULTING REPORT PANEL
            // =================================================================
            _reportPanel = new Border
            {
                Background = Palette.BgReport,
                BorderBrush = Palette.Teal,
                BorderThickness = new Thickness(1.6),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(20, 18, 20, 18),
                Visibility = Visibility.Collapsed
            };
            var repStack = new StackPanel();

            // A. Executive Top Banner (Ref + Methodology + Health Score)
            var repTop = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            repTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            repTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var metaStack = new StackPanel();
            _lblReportRef = new TextBlock { FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = Palette.Amber };
            metaStack.Children.Add(_lblReportRef);
            metaStack.Children.Add(new TextBlock { Text = "📋 التقرير الاستشاري التنفيذي ومصفوفة القرار المالي/الإداري", FontSize = 17, FontWeight = FontWeights.Bold, Foreground = Palette.TextPrimary, Margin = new Thickness(0, 2, 0, 2) });
            _lblReportMeth = new TextBlock { FontSize = 12, Foreground = Palette.TextSecondary };
            metaStack.Children.Add(_lblReportMeth);
            Grid.SetColumn(metaStack, 0);
            repTop.Children.Add(metaStack);

            _scoreBadgeBox = new Border { Background = Palette.BgGreenSoft, BorderBrush = Palette.Green, BorderThickness = new Thickness(1.4), CornerRadius = new CornerRadius(11), Padding = new Thickness(14, 8, 14, 8), VerticalAlignment = VerticalAlignment.Center };
            var scStack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
            _lblReportScore = new TextBlock { FontSize = 20, FontWeight = FontWeights.Bold, Foreground = Palette.Green, HorizontalAlignment = HorizontalAlignment.Center };
            _lblReportBadge = new TextBlock { FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = Palette.TextPrimary, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 2, 0, 0) };
            scStack.Children.Add(_lblReportScore);
            scStack.Children.Add(_lblReportBadge);
            _scoreBadgeBox.Child = scStack;
            Grid.SetColumn(_scoreBadgeBox, 1);
            repTop.Children.Add(_scoreBadgeBox);
            repStack.Children.Add(repTop);

            // B. Executive Summary Box
            var sumBox = new Border { Background = Palette.BgCard, BorderBrush = Palette.Teal, BorderThickness = new Thickness(0, 0, 4, 0), CornerRadius = new CornerRadius(8), Padding = new Thickness(14, 11, 14, 11), Margin = new Thickness(0, 0, 0, 14) };
            var sumStack = new StackPanel();
            sumStack.Children.Add(new TextBlock { Text = "📌 الملخص التنفيذي لصانع القرار:", FontSize = 13, FontWeight = FontWeights.Bold, Foreground = Palette.Teal, Margin = new Thickness(0, 0, 0, 4) });
            _lblExecSummary = new TextBlock { FontSize = 13.3, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, LineHeight = 21 };
            sumStack.Children.Add(_lblExecSummary);
            sumBox.Child = sumStack;
            repStack.Children.Add(sumBox);

            // C. 2x2 KPI Cards Grid
            _reportKpisGrid = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            _reportKpisGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _reportKpisGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _reportKpisGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _reportKpisGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            repStack.Children.Add(_reportKpisGrid);

            // D. Structured Analytical & Scenario Table
            var tblWrap = new Border { Background = Palette.BgCard, BorderBrush = Palette.BorderSubtle, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(13, 11, 13, 11), Margin = new Thickness(0, 0, 0, 14) };
            var tblOuter = new StackPanel();
            _lblTableTitle = new TextBlock { FontSize = 13.8, FontWeight = FontWeights.Bold, Foreground = Palette.Amber, Margin = new Thickness(0, 0, 0, 9) };
            tblOuter.Children.Add(_lblTableTitle);
            _reportTableHost = new StackPanel();
            tblOuter.Children.Add(_reportTableHost);
            tblWrap.Child = tblOuter;
            repStack.Children.Add(tblWrap);

            // E. Red Flags Alert Box (Dynamic)
            _redFlagsBox = new Border { Background = Palette.BgRedSoft, BorderBrush = Palette.Red, BorderThickness = new Thickness(1.2), CornerRadius = new CornerRadius(9), Padding = new Thickness(13, 10, 13, 10), Margin = new Thickness(0, 0, 0, 14), Visibility = Visibility.Collapsed };
            var rfOuter = new StackPanel();
            rfOuter.Children.Add(new TextBlock { Text = "🚨 رادار التحذيرات والثغرات الحرجة المرصودة من أرقامك:", FontSize = 13.2, FontWeight = FontWeights.Bold, Foreground = Palette.Red, Margin = new Thickness(0, 0, 0, 5) });
            _redFlagsHost = new StackPanel();
            rfOuter.Children.Add(_redFlagsHost);
            _redFlagsBox.Child = rfOuter;
            repStack.Children.Add(_redFlagsBox);

            // F. Deep Root Diagnosis
            var diagBox = new Border { Background = Palette.BgInput, BorderBrush = Palette.BorderSubtle, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(14, 11, 14, 11), Margin = new Thickness(0, 0, 0, 14) };
            var dgStack = new StackPanel();
            dgStack.Children.Add(new TextBlock { Text = "🔍 التشخيص الجذري والتحليل الاستشاري:", FontSize = 13.5, FontWeight = FontWeights.Bold, Foreground = Palette.Amber, Margin = new Thickness(0, 0, 0, 5) });
            _lblReportDiag = new TextBlock { FontSize = 13.2, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, LineHeight = 21 };
            dgStack.Children.Add(_lblReportDiag);
            diagBox.Child = dgStack;
            repStack.Children.Add(diagBox);

            // G. Dynamic 3-Phase Action Roadmap
            repStack.Children.Add(new TextBlock { Text = "✅ خارطة الطريق التنفيذية المخصصة على مقاس أرقامك (3 مراحل زمنية):", FontSize = 14, FontWeight = FontWeights.Bold, Foreground = Palette.Teal, Margin = new Thickness(0, 0, 0, 8) });
            _reportStepsHost = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };
            repStack.Children.Add(_reportStepsHost);

            // H. Export Actions
            var actionsBar = new WrapPanel { Orientation = Orientation.Horizontal };
            var btnPdf = MakeActionButton("🖨️ طباعة / حفظ التقرير الاستشاري PDF (A4)", Palette.Amber, Palette.TextDark, (s, e) => ExportOrPrintPdf());
            btnPdf.Margin = new Thickness(0, 0, 10, 6);
            var btnHtml = MakeActionButton("📄 حفظ نسخة تقرير HTML رسمية", Palette.BgCardElevated, Palette.TextPrimary, (s, e) => SaveOfficialHtmlReport());
            btnHtml.Margin = new Thickness(0, 0, 10, 6);
            var btnCopyAbk = MakeActionButton("🤖 نسخ وإرسال التقرير لعبقرينو", Palette.BgCardElevated, Palette.Teal, (s, e) => SendToAbkrino());
            btnCopyAbk.Margin = new Thickness(0, 0, 10, 6);
            actionsBar.Children.Add(btnPdf);
            actionsBar.Children.Add(btnHtml);
            actionsBar.Children.Add(btnCopyAbk);
            repStack.Children.Add(actionsBar);

            _reportPanel.Child = repStack;
            wsStack.Children.Add(_reportPanel);

            _mainScroll.Content = wsStack;
            Grid.SetColumn(_mainScroll, 1);
            body.Children.Add(_mainScroll);
            Grid.SetRow(body, 1);
            root.Children.Add(body);

            // 3. Footer
            var footer = new Border { Background = Palette.BgSidebar, BorderBrush = Palette.BorderSubtle, BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(18, 7, 18, 7) };
            _statusText = new TextBlock { Text = "⚡ يعمل 100% أوفلاين على جهازك (0 MB سحب إنترنت) • فحص مدخلات صارم + تقارير استشارية v1.1.0 • ABKRINO MIT", FontSize = 11.5, Foreground = Palette.TextSecondary };
            footer.Child = _statusText;
            Grid.SetRow(footer, 2);
            root.Children.Add(footer);

            Content = root;
        }

        private Border MakeGuideSubBox(string heading, TextBlock bodyLabel)
        {
            var b = new Border { Background = Palette.BgInput, BorderBrush = Palette.BorderSubtle, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(11, 9, 11, 9), Margin = new Thickness(4, 0, 4, 0) };
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = heading, FontSize = 12.2, FontWeight = FontWeights.Bold, Foreground = Palette.Amber, Margin = new Thickness(0, 0, 0, 4) });
            sp.Children.Add(bodyLabel);
            b.Child = sp;
            return b;
        }

        private Border MakePill(string text, Brush bg, Brush fg)
        {
            return new Border { Background = bg, CornerRadius = new CornerRadius(999), Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 8, 0), Child = new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = fg } };
        }

        private Button MakeActionButton(string text, Brush bg, Brush fg, RoutedEventHandler onClick)
        {
            var btn = new Button { Content = text, Background = bg, Foreground = fg, BorderBrush = Palette.BorderSubtle, BorderThickness = new Thickness(1), FontWeight = FontWeights.Bold, FontSize = 12.8, Padding = new Thickness(13, 8, 13, 8), Cursor = Cursors.Hand };
            var tpl = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            bd.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            bd.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            bd.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;
            btn.Template = tpl;
            btn.Click += onClick;
            return btn;
        }

        public void SelectTool(int idx, bool autoRunSample)
        {
            if (idx < 0 || idx >= _tools.Length) return;
            _currentTool = _tools[idx];

            for (int i = 0; i < _sidebarCards.Count; i++)
            {
                _sidebarCards[i].BorderBrush = (i == idx) ? Palette.Accent : Palette.BorderSubtle;
                _sidebarCards[i].BorderThickness = new Thickness((i == idx) ? 1.8 : 1.0);
                _sidebarCards[i].Background = (i == idx) ? Palette.BgCardElevated : Palette.BgCard;
            }

            _lblToolBadge.Text = "✦ " + _currentTool.Badge + "  |  " + _currentTool.Methodology;
            _lblToolTitle.Text = _currentTool.TitleAr;
            _lblHowToUse.Text = _currentTool.HowToUse;
            _lblWhenToUse.Text = _currentTool.WhenToUse;
            _lblExample.Text = _currentTool.ExampleAr;

            _validationBanner.Visibility = Visibility.Collapsed;
            _fieldsHost.Children.Clear();
            _inputBoxes.Clear();

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            for (int i = 0; i < _currentTool.Fields.Length; i++)
            {
                var f = _currentTool.Fields[i];
                int row = i / 2;
                int col = i % 2;
                while (grid.RowDefinitions.Count <= row)
                    grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                var cell = new StackPanel { Margin = new Thickness(5, 0, 5, 10) };
                string unitTag = string.IsNullOrEmpty(f.Unit) ? "" : " [" + f.Unit + "]";
                cell.Children.Add(new TextBlock
                {
                    Text = f.Label + unitTag,
                    FontSize = 12.2,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Palette.TextSecondary,
                    Margin = new Thickness(0, 0, 0, 4),
                    TextWrapping = TextWrapping.Wrap
                });
                var tb = new TextBox
                {
                    Text = autoRunSample ? f.DefaultVal : "",
                    ToolTip = f.Hint,
                    Background = Palette.BgInput,
                    Foreground = Palette.TextPrimary,
                    CaretBrush = Palette.Teal,
                    BorderBrush = Palette.BorderSubtle,
                    BorderThickness = new Thickness(1.2),
                    Padding = new Thickness(10, 7, 10, 7),
                    FontSize = 13.3
                };
                tb.TextChanged += (s, e) => { tb.BorderBrush = Palette.BorderSubtle; };
                _inputBoxes[f.Key] = tb;
                cell.Children.Add(tb);

                if (_currentTool.Fields.Length % 2 == 1 && i == _currentTool.Fields.Length - 1)
                {
                    Grid.SetRow(cell, row);
                    Grid.SetColumn(cell, 0);
                    Grid.SetColumnSpan(cell, 2);
                }
                else
                {
                    Grid.SetRow(cell, row);
                    Grid.SetColumn(cell, col);
                }
                grid.Children.Add(cell);
            }
            _fieldsHost.Children.Add(grid);

            if (autoRunSample) RunCalculation();
            else
            {
                _reportPanel.Visibility = Visibility.Collapsed;
                _mainScroll.ScrollToTop();
            }
        }

        public void ClearInputs()
        {
            if (_currentTool == null) return;
            foreach (var kv in _inputBoxes)
            {
                kv.Value.Text = "";
                kv.Value.BorderBrush = Palette.BorderSubtle;
            }
            _validationBanner.Visibility = Visibility.Collapsed;
            _reportPanel.Visibility = Visibility.Collapsed;
            _statusText.Text = "✍️ تم تفريغ الخانات — أدخل بيانات نشاطك الحقيقية واضغط «افحص المدخلات وطلّع التقرير».";
        }

        public void FillSampleInputs()
        {
            if (_currentTool == null) return;
            foreach (var f in _currentTool.Fields)
            {
                if (_inputBoxes.ContainsKey(f.Key))
                {
                    _inputBoxes[f.Key].Text = f.DefaultVal;
                    _inputBoxes[f.Key].BorderBrush = Palette.BorderSubtle;
                }
            }
            RunCalculation();
        }

        public void RunCalculation()
        {
            if (_currentTool == null) return;
            var rawVals = new Dictionary<string, string>();
            foreach (var f in _currentTool.Fields)
            {
                if (_inputBoxes.ContainsKey(f.Key))
                {
                    _inputBoxes[f.Key].BorderBrush = Palette.BorderSubtle;
                    rawVals[f.Key] = _inputBoxes[f.Key].Text;
                }
            }

            Dictionary<string, double> numVals;
            Dictionary<string, string> strVals;
            List<ValidationIssue> issues;
            if (!InputValidator.Validate(_currentTool, rawVals, out numVals, out strVals, out issues))
            {
                _validationListHost.Children.Clear();
                foreach (var iss in issues)
                {
                    if (!string.IsNullOrEmpty(iss.FieldKey) && _inputBoxes.ContainsKey(iss.FieldKey))
                        _inputBoxes[iss.FieldKey].BorderBrush = Palette.Red;
                    _validationListHost.Children.Add(new TextBlock
                    {
                        Text = "• " + iss.Message,
                        FontSize = 12.4,
                        Foreground = Palette.TextPrimary,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(0, 0, 0, 3)
                    });
                }
                _validationBanner.Visibility = Visibility.Visible;
                _reportPanel.Visibility = Visibility.Collapsed;
                _statusText.Text = "⚠️ يوجد (" + issues.Count + ") خطأ في المدخلات — يرجى تصحيح الخانات المحددة بالأحمر.";
                return;
            }

            _validationBanner.Visibility = Visibility.Collapsed;
            _latestReport = ReportCalculator.Compute(_currentTool, numVals, strVals);
            RenderExecutiveReport(_latestReport);
        }

        private void RenderExecutiveReport(DiagnosticReport r)
        {
            _lblReportRef.Text = "مرجع التقرير: #" + r.RefCode + "  •  تاريخ الإصدار: " + r.GeneratedAt;
            _lblReportMeth.Text = "المنهجية المعتمدة: " + r.Methodology;
            _lblReportScore.Text = r.HealthScore + " / 100";
            _lblReportBadge.Text = r.HealthBadge;

            Brush tierFg = r.TierLevel == "excellent" ? Palette.Green : (r.TierLevel == "good" ? Palette.Sky : (r.TierLevel == "warning" ? Palette.Amber : Palette.Red));
            Brush tierBg = r.TierLevel == "excellent" ? Palette.BgGreenSoft : (r.TierLevel == "good" ? Palette.BgBlueSoft : (r.TierLevel == "warning" ? Palette.AccentSoft : Palette.BgRedSoft));
            _scoreBadgeBox.Background = tierBg;
            _scoreBadgeBox.BorderBrush = tierFg;
            _lblReportScore.Foreground = tierFg;

            _lblExecSummary.Text = r.ExecSummary;

            // Render 2x2 KPI Cards
            _reportKpisGrid.Children.Clear();
            for (int i = 0; i < r.Kpis.Count && i < 4; i++)
            {
                var k = r.Kpis[i];
                Brush kColor = k.Status == "good" ? Palette.Green : (k.Status == "bad" ? Palette.Red : (k.Status == "warn" ? Palette.Amber : Palette.Sky));
                var card = new Border
                {
                    Background = Palette.BgCard,
                    BorderBrush = kColor,
                    BorderThickness = new Thickness(0, 0, 3.5, 0),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(13, 10, 13, 10),
                    Margin = new Thickness(4, 4, 4, 4)
                };
                var ks = new StackPanel();
                ks.Children.Add(new TextBlock { Text = k.Label, FontSize = 11.8, FontWeight = FontWeights.SemiBold, Foreground = Palette.TextSecondary });
                ks.Children.Add(new TextBlock { Text = k.Value, FontSize = 18.5, FontWeight = FontWeights.Bold, Foreground = kColor, Margin = new Thickness(0, 3, 0, 3), TextWrapping = TextWrapping.Wrap });
                ks.Children.Add(new TextBlock { Text = k.Sub, FontSize = 11.4, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap });
                card.Child = ks;
                Grid.SetRow(card, i / 2);
                Grid.SetColumn(card, i % 2);
                _reportKpisGrid.Children.Add(card);
            }

            // Render Analytical Multi-Column Table
            _lblTableTitle.Text = "📊 " + r.TableTitle;
            _reportTableHost.Children.Clear();
            if (r.TableHeaders != null && r.TableHeaders.Length > 0)
            {
                int cols = r.TableHeaders.Length;
                var headBorder = new Border { Background = Palette.BgTableHead, CornerRadius = new CornerRadius(6, 6, 0, 0), Padding = new Thickness(8, 8, 8, 8) };
                var hGrid = MakeTableGridRow(cols);
                for (int c = 0; c < cols; c++)
                {
                    var tb = new TextBlock { Text = r.TableHeaders[c], FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Palette.Teal, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(5, 0, 5, 0) };
                    Grid.SetColumn(tb, c);
                    hGrid.Children.Add(tb);
                }
                headBorder.Child = hGrid;
                _reportTableHost.Children.Add(headBorder);

                for (int ri = 0; ri < r.TableRows.Count; ri++)
                {
                    var rowArr = r.TableRows[ri];
                    bool isLastSummary = (ri == r.TableRows.Count - 1 && r.TableRows.Count >= 4 && (rowArr[0].Contains("الإجمالي") || rowArr[0].Contains("الأثر") || rowArr[0].Contains("4.")));
                    var rBorder = new Border
                    {
                        Background = isLastSummary ? Palette.BgCardElevated : (ri % 2 == 1 ? Palette.BgTableAlt : Palette.BgInput),
                        BorderBrush = Palette.BorderSubtle,
                        BorderThickness = new Thickness(0, 0, 0, 1),
                        Padding = new Thickness(8, 8, 8, 8)
                    };
                    var rGrid = MakeTableGridRow(cols);
                    for (int c = 0; c < cols && c < rowArr.Length; c++)
                    {
                        var tb = new TextBlock
                        {
                            Text = rowArr[c],
                            FontSize = 12.1,
                            FontWeight = (c == 0 || isLastSummary) ? FontWeights.SemiBold : FontWeights.Normal,
                            Foreground = isLastSummary ? Palette.Amber : Palette.TextPrimary,
                            TextWrapping = TextWrapping.Wrap,
                            Margin = new Thickness(5, 0, 5, 0)
                        };
                        Grid.SetColumn(tb, c);
                        rGrid.Children.Add(tb);
                    }
                    rBorder.Child = rGrid;
                    _reportTableHost.Children.Add(rBorder);
                }
            }

            // Render Red Flags
            if (r.RedFlags != null && r.RedFlags.Count > 0)
            {
                _redFlagsHost.Children.Clear();
                foreach (var fl in r.RedFlags)
                {
                    _redFlagsHost.Children.Add(new TextBlock { Text = "⚠️ " + fl, FontSize = 12.5, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4) });
                }
                _redFlagsBox.Visibility = Visibility.Visible;
            }
            else
            {
                _redFlagsBox.Visibility = Visibility.Collapsed;
            }

            _lblReportDiag.Text = r.RootDiagnosis;

            // Render 3-Phase Action Roadmap
            _reportStepsHost.Children.Clear();
            for (int i = 0; i < r.ActionSteps.Count; i++)
            {
                var stepCard = new Border
                {
                    Background = Palette.BgCard,
                    BorderBrush = Palette.Teal,
                    BorderThickness = new Thickness(0, 0, 3, 0),
                    CornerRadius = new CornerRadius(7),
                    Padding = new Thickness(12, 9, 12, 9),
                    Margin = new Thickness(0, 0, 0, 7)
                };
                stepCard.Child = new TextBlock
                {
                    Text = "المرحلة " + (i + 1) + " — " + r.ActionSteps[i],
                    FontSize = 12.8,
                    Foreground = Palette.TextPrimary,
                    TextWrapping = TextWrapping.Wrap,
                    LineHeight = 20
                };
                _reportStepsHost.Children.Add(stepCard);
            }

            _reportPanel.Visibility = Visibility.Visible;
            _statusText.Text = "✅ صدر التقرير الاستشاري التنفيذي (#" + r.RefCode + " • التقييم " + r.HealthScore + "/100) — جاهز للطباعة PDF أو الإرسال لعبقرينو.";
        }

        private static Grid MakeTableGridRow(int cols)
        {
            var g = new Grid();
            for (int c = 0; c < cols; c++)
            {
                double star = (c == 0 || c == cols - 1) ? 1.35 : 1.0;
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(star, GridUnitType.Star) });
            }
            return g;
        }

        private void SaveOfficialHtmlReport()
        {
            if (_latestReport == null) RunCalculation();
            if (_latestReport == null) return;
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Title = "حفظ التقرير الاستشاري الرسمي (HTML قابل للطباعة A4 PDF)",
                Filter = "تقرير استشاري رسمي (*.html)|*.html",
                FileName = _latestReport.RefCode + "-" + _currentTool.Id + ".html"
            };
            if (dlg.ShowDialog() == true)
            {
                File.WriteAllText(dlg.FileName, BuildPrintableHtml(_latestReport), Encoding.UTF8);
                _statusText.Text = "📄 تم حفظ التقرير الاستشاري الرسمي بنجاح: " + dlg.FileName;
                try { Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true }); } catch { }
            }
        }

        private void ExportOrPrintPdf()
        {
            if (_latestReport == null) RunCalculation();
            if (_latestReport == null) return;
            try
            {
                var pd = new PrintDialog();
                try
                {
                    using (var server = new LocalPrintServer())
                    {
                        foreach (var pq in server.GetPrintQueues())
                        {
                            if (pq.Name != null && pq.Name.IndexOf("Print to PDF", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                pd.PrintQueue = pq;
                                break;
                            }
                        }
                    }
                }
                catch { }

                if (pd.ShowDialog() == true)
                {
                    var doc = BuildFlowDoc(_latestReport);
                    doc.PageHeight = pd.PrintableAreaHeight;
                    doc.PageWidth = pd.PrintableAreaWidth;
                    doc.ColumnWidth = pd.PrintableAreaWidth;
                    pd.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, _latestReport.RefCode);
                    _statusText.Text = "🖨️ تم تصدير التقرير الاستشاري إلى PDF بنجاح.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر الطباعة المباشرة، يمكنك حفظ نسخة التقرير HTML وطباعتها: " + ex.Message, "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private static FlowDocument BuildFlowDoc(DiagnosticReport r)
        {
            var doc = new FlowDocument { FlowDirection = FlowDirection.RightToLeft, FontFamily = new FontFamily("Segoe UI, Tahoma"), PagePadding = new Thickness(40) };
            doc.Blocks.Add(new Paragraph(new Bold(new Run("تقرير ABKRINO الاستشاري التنفيذي — " + r.ToolTitleAr))) { FontSize = 18, Margin = new Thickness(0, 0, 0, 4) });
            doc.Blocks.Add(new Paragraph(new Run("مرجع: #" + r.RefCode + "  |  التاريخ: " + r.GeneratedAt + "  |  المنهجية: " + r.Methodology + "  |  مؤشر الصحة: " + r.HealthScore + "/100 (" + r.HealthBadge + ")")) { FontSize = 11.5, Foreground = Brushes.Teal });

            var sumP = new Paragraph();
            sumP.Inlines.Add(new Bold(new Run("الملخص التنفيذي: ")));
            sumP.Inlines.Add(new Run(r.ExecSummary));
            sumP.Background = Brushes.AliceBlue;
            sumP.Padding = new Thickness(10);
            doc.Blocks.Add(sumP);

            doc.Blocks.Add(new Paragraph(new Bold(new Run("المؤشرات القياسية المحسوبة:"))) { FontSize = 13.5, Margin = new Thickness(0, 8, 0, 4) });
            var kList = new System.Windows.Documents.List();
            foreach (var k in r.Kpis) kList.ListItems.Add(new ListItem(new Paragraph(new Run(k.Label + ": " + k.Value + " — (" + k.Sub + ")")) { Margin = new Thickness(0, 0, 0, 3) }));
            doc.Blocks.Add(kList);

            if (r.TableHeaders != null && r.TableHeaders.Length > 0)
            {
                doc.Blocks.Add(new Paragraph(new Bold(new Run(r.TableTitle))) { FontSize = 13.5, Margin = new Thickness(0, 8, 0, 4) });
                var tbl = new Table { CellSpacing = 0, BorderBrush = Brushes.LightSlateGray, BorderThickness = new Thickness(1) };
                for (int c = 0; c < r.TableHeaders.Length; c++) tbl.Columns.Add(new TableColumn());
                var rg = new TableRowGroup();
                var hr = new TableRow { Background = Brushes.DarkSlateGray, Foreground = Brushes.White };
                foreach (var h in r.TableHeaders) hr.Cells.Add(new TableCell(new Paragraph(new Bold(new Run(h))) { FontSize = 11, Margin = new Thickness(4) }));
                rg.Rows.Add(hr);
                foreach (var row in r.TableRows)
                {
                    var tr = new TableRow();
                    foreach (var cell in row) tr.Cells.Add(new TableCell(new Paragraph(new Run(cell)) { FontSize = 11, Margin = new Thickness(4) }) { BorderBrush = Brushes.Gainsboro, BorderThickness = new Thickness(0, 0, 0, 1) });
                    rg.Rows.Add(tr);
                }
                tbl.RowGroups.Add(rg);
                doc.Blocks.Add(tbl);
            }

            if (r.RedFlags.Count > 0)
            {
                doc.Blocks.Add(new Paragraph(new Bold(new Run("تحذيرات وثغرات حرجة:"))) { FontSize = 13, Foreground = Brushes.DarkRed });
                var fList = new System.Windows.Documents.List();
                foreach (var fl in r.RedFlags) fList.ListItems.Add(new ListItem(new Paragraph(new Run(fl)) { Foreground = Brushes.DarkRed }));
                doc.Blocks.Add(fList);
            }

            doc.Blocks.Add(new Paragraph(new Bold(new Run("التشخيص الجذري:"))) { FontSize = 13.5 });
            doc.Blocks.Add(new Paragraph(new Run(r.RootDiagnosis)) { FontSize = 12 });
            doc.Blocks.Add(new Paragraph(new Bold(new Run("خارطة الطريق التنفيذية (3 مراحل):"))) { FontSize = 13.5 });
            var sl = new System.Windows.Documents.List { MarkerStyle = TextMarkerStyle.Decimal };
            foreach (var s in r.ActionSteps) sl.ListItems.Add(new ListItem(new Paragraph(new Run(s)) { FontSize = 12 }));
            doc.Blocks.Add(sl);
            return doc;
        }

        private static string BuildPrintableHtml(DiagnosticReport r)
        {
            Func<string, string> E = System.Net.WebUtility.HtmlEncode;
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html lang='ar' dir='rtl'><head><meta charset='UTF-8'/>");
            sb.AppendLine("<title>تقرير استشاري #" + E(r.RefCode) + " — " + E(r.ToolTitleAr) + "</title>");
            sb.AppendLine("<style>body{font-family:'Segoe UI',Tahoma,sans-serif;background:#f1f5f9;margin:0;padding:26px;color:#0f172a;line-height:1.7;} .sheet{max-width:960px;margin:0 auto;background:#fff;border-radius:14px;padding:32px;box-shadow:0 10px 30px rgba(15,23,42,0.08);border-top:6px solid #0d9488;} .hdr{display:flex;justify-content:space-between;align-items:flex-start;gap:16px;border-bottom:2px solid #e2e8f0;padding-bottom:16px;margin-bottom:18px;} h1{margin:4px 0;font-size:21px;color:#0f172a;} .ref{font-size:12px;color:#0d9488;font-weight:700;} .meth{font-size:12.5px;color:#64748b;} .score{background:#f0fdfa;border:2px solid #0d9488;border-radius:12px;padding:10px 18px;text-align:center;min-width:160px;} .score strong{display:block;font-size:24px;color:#0f766e;} .score span{font-size:12px;font-weight:700;color:#1e293b;} .sum{background:#f8fafc;border-right:4px solid #0d9488;padding:13px 16px;border-radius:8px;margin-bottom:18px;font-size:14px;} .kpis{display:grid;grid-template-columns:1fr 1fr;gap:12px;margin-bottom:20px;} .kpi{border:1px solid #cbd5e1;border-right:4px solid #0284c7;border-radius:10px;padding:12px 14px;background:#fff;} .kpi small{color:#64748b;font-weight:700;display:block;} .kpi strong{font-size:19px;color:#0f172a;display:block;margin:3px 0;} .kpi span{font-size:12px;color:#475569;} table{width:100%;border-collapse:collapse;margin:10px 0 20px;font-size:13px;} th{background:#0f172a;color:#fff;padding:10px;text-align:right;} td{padding:10px;border-bottom:1px solid #e2e8f0;} tr:nth-child(even) td{background:#f8fafc;} .flags{background:#fef2f2;border:1px solid #ef4444;border-radius:10px;padding:12px 16px;margin-bottom:18px;color:#991b1b;} .diag{background:#fffbeb;border-right:4px solid #f59e0b;padding:13px 16px;border-radius:8px;margin-bottom:18px;} .step{background:#f0fdf4;border-right:4px solid #10b981;padding:10px 14px;border-radius:7px;margin-bottom:8px;font-weight:600;} .ftr{margin-top:24px;padding-top:12px;border-top:1px solid #e2e8f0;display:flex;justify-content:space-between;font-size:12px;color:#64748b;} @media print{body{background:#fff;padding:0;} .sheet{box-shadow:none;padding:12px;} .no-print{display:none;}}</style></head><body><div class='sheet'>");
            sb.AppendLine("<div class='no-print' style='text-align:left;margin-bottom:10px;'><button onclick='window.print()' style='background:#0d9488;color:#fff;border:0;padding:8px 16px;border-radius:7px;font-weight:700;cursor:pointer;'>🖨️ طباعة / حفظ PDF الآن</button></div>");
            sb.AppendLine("<div class='hdr'><div><div class='ref'>ABKRINO EXECUTIVE ADVISORY REPORT • #" + E(r.RefCode) + "</div><h1>" + E(r.ToolTitleAr) + "</h1><div class='meth'>المنهجية: " + E(r.Methodology) + " | التاريخ: " + E(r.GeneratedAt) + "</div></div><div class='score'><strong>" + r.HealthScore + " / 100</strong><span>" + E(r.HealthBadge) + "</span></div></div>");
            sb.AppendLine("<div class='sum'><strong>📌 الملخص التنفيذي:</strong><br/>" + E(r.ExecSummary) + "</div>");
            sb.AppendLine("<div class='kpis'>");
            foreach (var k in r.Kpis) sb.AppendLine("<div class='kpi'><small>" + E(k.Label) + "</small><strong>" + E(k.Value) + "</strong><span>" + E(k.Sub) + "</span></div>");
            sb.AppendLine("</div>");
            if (r.TableHeaders != null && r.TableHeaders.Length > 0)
            {
                sb.AppendLine("<h3 style='margin:0 0 6px;font-size:15px;'>📊 " + E(r.TableTitle) + "</h3><table><thead><tr>");
                foreach (var h in r.TableHeaders) sb.AppendLine("<th>" + E(h) + "</th>");
                sb.AppendLine("</tr></thead><tbody>");
                foreach (var row in r.TableRows)
                {
                    sb.AppendLine("<tr>");
                    foreach (var c in row) sb.AppendLine("<td>" + E(c) + "</td>");
                    sb.AppendLine("</tr>");
                }
                sb.AppendLine("</tbody></table>");
            }
            if (r.RedFlags.Count > 0)
            {
                sb.AppendLine("<div class='flags'><strong>🚨 تحذيرات وثغرات حرجة يجب الانتباه لها:</strong><ul style='margin:6px 0 0;'>");
                foreach (var fl in r.RedFlags) sb.AppendLine("<li>" + E(fl) + "</li>");
                sb.AppendLine("</ul></div>");
            }
            sb.AppendLine("<div class='diag'><strong>🔍 التشخيص الجذري والتحليل الاستشاري:</strong><br/>" + E(r.RootDiagnosis) + "</div>");
            sb.AppendLine("<h3 style='margin:0 0 8px;font-size:15px;'>✅ خارطة الطريق التنفيذية الموصى بها:</h3>");
            for (int i = 0; i < r.ActionSteps.Count; i++) sb.AppendLine("<div class='step'>المرحلة " + (i + 1) + " — " + E(r.ActionSteps[i]) + "</div>");
            sb.AppendLine("<div class='ftr'><span>صدر بواسطة حزمة برامج ABKRINO التشخيصية الأوفلاين (www.abkrino.app)</span><span>Offline-First Advisory Engine v1.1.0</span></div></div></body></html>");
            return sb.ToString();
        }

        private void SendToAbkrino()
        {
            if (_latestReport == null) RunCalculation();
            if (_latestReport == null) return;
            try
            {
                Clipboard.SetText(_latestReport.PlainSummaryForAbkrino);
                _statusText.Text = "📋 تم نسخ التقرير الاستشاري الكامل للحافظة! يمكنك لصقه مباشرة في شات عبقرينو.";
                var res = MessageBox.Show(
                    "تم نسخ التقرير الاستشاري الكامل (#" + _latestReport.RefCode + ") إلى الحافظة بنجاح!\n\nهل تريد فتح استوديو عبقرينو الآن لمناقشة خطة التنفيذ على مقاس أرقامك؟",
                    "إرسال التقرير لعبقرينو",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    Process.Start(new ProcessStartInfo("https://www.abkrino.app/planning.html?tool=" + _currentTool.Id) { UseShellExecute = true });
                }
            }
            catch { }
        }

        public void SaveAuthenticScreenshot(string outPngPath)
        {
            Width = 1380;
            Height = 1040;
            Measure(new Size(1380, 1040));
            Arrange(new Rect(0, 0, 1380, 1040));
            UpdateLayout();

            var contentVisual = Content as FrameworkElement;
            if (contentVisual == null) return;
            contentVisual.Measure(new Size(1380, 1020));
            contentVisual.Arrange(new Rect(0, 0, 1380, 1020));
            contentVisual.UpdateLayout();

            var rtb = new RenderTargetBitmap(1380, 1020, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(contentVisual);

            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPngPath)));
            using (var fs = File.Create(outPngPath)) { enc.Save(fs); }
        }
    }

    public static class Program
    {
        private static ToolDef[] BuildCatalog()
        {
            return new ToolDef[]
            {
            new ToolDef(
                "break_even",
                "تحليل التعادل وهامش المساهمة وهامش الأمان الفعلي",
                "حاسبة نقطة التعادل وحساسية الربحية (CVP & Break-Even)",
                "Cost-Volume-Profit (CVP) & Margin of Safety Analyzer",
                "Managerial Accounting CVP (Contribution Margin • Break-Even • Margin of Safety)",
                "دخّل إجمالي مصاريفك الثابتة شهرياً، ومتوسط سعر بيع القطعة/الفاتورة، والتكلفة المتغيرة المباشرة للقطعة/الفاتورة، ومتوسط عدد البيعات الفعلي شهرياً حالياً.",
                "لمعرفة كام فاتورة لازم تبيعها كل شهر وكل يوم لتغطية مصاريفك، وهل وضعك الحالي فوق التعادل بـ «هامش أمان» مريح ولا بتبيع بخسارة خفية!",
                "محل مصاريفه الثابتة 24,000 ج.م، وسعر الفاتورة 400 ج.م وتكلفتها المباشرة 250 ج.م، وبيبيع حالياً 210 فاتورة/شهر: التعادل عند 160 فاتورة، وصافي ربحه الحالي +7,500 ج.م بهامش أمان 23.8%.",
                "break_even",
                new FieldDef[] { new FieldDef("fixed_costs_egp", "1. إجمالي المصاريف الثابتة شهرياً (إيجار + رواتب + كهرباء وإنترنت)", "currency", "24000", "ج.م", true, 100.0, true, 1000000000.0, "مثال: 24000"), new FieldDef("unit_price_egp", "2. متوسط سعر بيع القطعة أو الفاتورة الواحدة", "currency", "400", "ج.م", true, 1.0, true, 1000000000.0, "مثال: 400"), new FieldDef("unit_cost_egp", "3. التكلفة المباشرة المتغيرة للقطعة/الفاتورة (بضاعة + تغليف + عمولة)", "currency", "250", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 250"), new FieldDef("current_units_month", "4. متوسط عدد البيعات أو الفواتير الشهرية الفعلية حالياً", "int", "210", "فاتورة/شهر", true, 0.0, true, 100000000.0, "مثال: 210") }
            ),
            new ToolDef(
                "roi_calc",
                "جدوى الاستثمار وفترة الاسترداد وصافي العائد لـ 24 شهراً",
                "حاسبة العائد على الاستثمار وفترة الاسترداد (ROI & Payback)",
                "Capital ROI, Net Monthly Cash Benefit & 24-Month Payback",
                "Capital Budgeting Payback Period, Annualized ROI & Net Benefit Schedule",
                "دخّل تكلفة التأسيس/الشراء المبدئية، وأي مصروف تشغيل أو اشتراك شهري مستمر للنظام/المعدة، وإجمالي الوفر أو الربح الشهري الإضافي المتوقع.",
                "قبل شراء سيستم، ماكينة، أو تجهيز فرع جديد؛ عشان تحسب الصافي الحقيقي بعد مصاريف التشغيل وتعرف فلوسك هترجع في كام يوم بالظبط.",
                "نظام كاشير ومخازن بـ 5,900 ج.م ومصروف تشغيل شهري 0 ج.م يوفر عجز وهالك بـ 4,500 ج.م شهرياً: يسترد تمنه في 39 يوماً ويحقق +48,100 ج.م صافي السنة الأولى (ROI 815%).",
                "roi_calc",
                new FieldDef[] { new FieldDef("investment_egp", "1. إجمالي مبلغ الاستثمار المبدئي (شراء / تأسيس)", "currency", "5900", "ج.م", true, 100.0, true, 1000000000.0, "مثال: 5900"), new FieldDef("monthly_saved_or_gained_egp", "2. إجمالي الوفر الشهري (منع هالك/عجز) + الربح الإضافي", "currency", "4500", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 4500"), new FieldDef("monthly_opex_egp", "3. مصروف التشغيل أو الاشتراك الشهري المستمر للحل (0 إن لم يوجد)", "currency", "0", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 0") }
            ),
            new ToolDef(
                "budget_cashflow",
                "اختبار سيولة الخزنة وشهور الأمان وتحصيل الآجل",
                "تحليل الميزانية والتدفقات النقدية وأمان الخزنة (Cash-Flow Runway)",
                "Treasury Cash-Flow, AR Recovery & Runway Stress-Tester",
                "Working Capital Cash-Flow, Net Burn/Surplus & Runway Stress Testing",
                "دخّل الكاش المحصّل فعلياً هذا الشهر، وإجمالي المدفوعات النقدية الشهرية، والمديونيات المتأخرة عند العملاء بره، والالتزامات العاجلة للموردين، ورصيد الخزنة/البنك المتاح الآن.",
                "لما تشوف مبيعات ورقية كبيرة بس الخزنة مضغوطة آخر الشهر، وعايز تعرف عندك كام شهر أمان نقدي (Runway) وإيه أثر تحصيل الآجل فوراً.",
                "تحصيل نقدي 95,000 ج.م ومصروفات 88,000 ج.م ومديونيات ليك بره 52,000 ج.م والتزامات موردين 25,000 ج.م وخزنة 45,000 ج.م: التقرير يختبر 3 سيناريوهات سيولة وأمان الخزنة.",
                "budget_cashflow",
                new FieldDef[] { new FieldDef("cash_in_egp", "1. إجمالي الكاش المحصّل فعلياً في الخزنة/البنك شهرياً", "currency", "95000", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 95000"), new FieldDef("cash_out_egp", "2. إجمالي المصروفات والمدفوعات النقدية الشهرية الثابتة والمتغيرة", "currency", "88000", "ج.م", true, 100.0, true, 1000000000.0, "مثال: 88000"), new FieldDef("overdue_ar_egp", "3. إجمالي المديونيات المتأخرة ليك عند العملاء بالخارج (آجل)", "currency", "52000", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 52000"), new FieldDef("urgent_ap_egp", "4. دفعات والتزامات موردين مستحقة خلال 30 يوم", "currency", "25000", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 25000"), new FieldDef("cash_reserve_egp", "5. الرصيد النقدي السائل المتاح في الخزنة والبنك اليوم", "currency", "45000", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 45000") }
            ),
            new ToolDef(
                "gap_analysis",
                "هندسة سد فجوة الدخل بـ 3 روافع بيعية",
                "تحليل الفجوة المالية وهندسة التارجت اليومي (Revenue Gap Engine)",
                "Financial Gap & Multi-Lever Target Decomposer",
                "3-Lever Revenue Bridge (Volume Lever • AOV Margin Lever • Conversion Lever)",
                "دخّل صافي دخلك الشهري الحالي، والهدف الشهري المطلوب الوصول إليه، ومتوسط صافي ربحك في البيعة الواحدة، وعدد أيام العمل شهرياً.",
                "لتفكيك أي هدف مالي شهري كبير (مثل الانتقال من 20,000 إلى 50,000 ج.م صافي شهرياً) إلى جدول يومي هادئ ومقارنة سد الفجوة بالحجم فقط أو برفع قيمة البيعة.",
                "الانتقال من 20,000 إلى 50,000 ج.م بربح 500 ج.م للبيعة على 26 يوم عمل: الفجوة 30,000 ج.م تحتاج +2.3 بيعة يومياً فقط، أو +1.4 بيعة يومياً عند رفع ربح البيعة 20%!",
                "gap_analysis",
                new FieldDef[] { new FieldDef("current_monthly_egp", "1. صافي الدخل أو الربح الشهري الحالي", "currency", "20000", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 20000"), new FieldDef("target_monthly_egp", "2. صافي الدخل الشهري المستهدف الوصول إليه", "currency", "50000", "ج.م", true, 500.0, true, 1000000000.0, "مثال: 50000"), new FieldDef("profit_per_sale_egp", "3. متوسط صافي الربح في البيعة أو التعاقد الواحد", "currency", "500", "ج.م", true, 10.0, true, 1000000000.0, "مثال: 500"), new FieldDef("work_days_month", "4. عدد أيام العمل الفعلية في الشهر", "int", "26", "يوم/شهر", true, 1.0, true, 31.0, "مثال: 26") }
            ),
            new ToolDef(
                "swot",
                "مصفوفة TOWS الاستراتيجية المتقاطعة + تقييم الجاهزية",
                "تحليل SWOT ومصفوفة TOWS الاستراتيجية الرباعية",
                "SWOT & TOWS Cross-Impact Strategic Matrix",
                "Heinz Weihrich TOWS Cross-Impact Matrix (SO • WO • ST • WT Strategies)",
                "اكتب أهم نقطة قوة، وأخطر نقطة ضعف داخلية، وأقرب فرصة سوقية، وأكبر تهديد خارجي، مع تقييم قوة ميزتك وجاهزيتك الداخلية من 10 لبناء مصفوفة TOWS الرباعية.",
                "عند التخطيط لربع سنة جديد أو قرار توسع، لتحويل نقاط SWOT من مجرد قائمة كلام إلى 4 استراتيجيات متقاطعة (هجوم SO • إصلاح WO • تحصين ST • طوارئ WT).",
                "مصنع قوته سمعة الجودة (8/10) وضعفه الإدارة الورقية (4/10) وفرصته التوريد للمحافظات وتهديده تذبذب الخامات: التقرير يولد الـ 4 استراتيجيات المتقاطعة ومؤشر الجاهزية الاستراتيجية.",
                "swot",
                new FieldDef[] { new FieldDef("strength", "1. أهم نقطة قوة حقيقية تميزك في السوق (Strength)", "text", "جودة تصنيع ممتازة وثقة قوية وسط تجار الجملة", "", false, 0, false, 0, "مثال: جودة تصنيع ممتازة وثقة قوية وسط تجار الجملة"), new FieldDef("weakness", "2. أكبر نقطة ضعف داخلية تعطل نموك (Weakness)", "text", "الاعتماد على الدفاتر الورقية وغياب متابعة المبيعات والمخزون لحظياً", "", false, 0, false, 0, "مثال: الاعتماد على الدفاتر الورقية وغياب متابعة المبيعات والمخزون لحظياً"), new FieldDef("opportunity", "3. أقرب فرصة سوقية قابلة للاقتناص (Opportunity)", "text", "فتح التوريد المباشر لتجار المحافظات عبر كتالوج وطلب أونلاين", "", false, 0, false, 0, "مثال: فتح التوريد المباشر لتجار المحافظات عبر كتالوج وطلب أونلاين"), new FieldDef("threat", "4. أخطر تهديد خارجي يضغط على النشاط (Threat)", "text", "تذبذب أسعار الخامات ودخول منافسين يبيعون أونلاين بسرعة", "", false, 0, false, 0, "مثال: تذبذب أسعار الخامات ودخول منافسين يبيعون أونلاين بسرعة"), new FieldDef("strength_score", "5. درجة صلابة نقطة القوة وملاءمة الفرصة (من 1 إلى 10)", "score10", "8", "من 10", true, 1.0, true, 10.0, "مثال: 8"), new FieldDef("readiness_score", "6. درجة انضباط النظام الداخلي الحالي لمواجهة الضعف والتهديد (من 1 إلى 10)", "score10", "4", "من 10", true, 1.0, true, 10.0, "مثال: 4") }
            ),
            new ToolDef(
                "pestel",
                "حساب تآكل الهامش وتسعير الإحلال وقت الغلاء",
                "تحليل PESTEL لصدمات التكاليف وتسعير الإحلال (Inflation Shield)",
                "PESTEL Cost-Shock & Replacement-Pricing Calculator",
                "PESTEL Macro Risk + Replacement-Cost Margin Protection Accounting",
                "دخّل قطاع نشاطك، ومبيعاتك الشهرية الحالية، وتكلفة الخامات/البضاعة الشهرية قبل الزيادة، ونسبة زيادة أسعار الخامات والتشغيل (%)، وطريقة التسعير الحالية.",
                "لما أسعار الخامات أو الشحن أو الطاقة ترتفع وتكتشف إنك بتبيع بسعر الفاتورة القديمة فبتاكل من رأس مالك العامل ومبتعرفش تشتري نفس كمية البضاعة!",
                "مصنع مبيعاته 200,000 ج.م وتكلفة خاماته 130,000 ج.م وزادت الخامات 20%: البيع بالسعر القديم يأكل 26,000 ج.م من الربح شهرياً (312 ألف سنوياً!)، والتقرير يحسب نسبة تعديل السعر المطلوبة بالظبط.",
                "pestel",
                new FieldDef[] { new FieldDef("industry", "1. قطاع الصناعة أو التجارة", "text", "تصنيع وتعبئة منتجات غذائية ومنظفات", "", false, 0, false, 0, "مثال: تصنيع وتعبئة منتجات غذائية ومنظفات"), new FieldDef("monthly_rev_egp", "2. إجمالي المبيعات الشهرية الحالية", "currency", "200000", "ج.م", true, 1000.0, true, 1000000000.0, "مثال: 200000"), new FieldDef("monthly_cogs_egp", "3. تكلفة الخامات/البضاعة المباشرة شهرياً (قبل موجة الزيادة)", "currency", "130000", "ج.م", true, 100.0, true, 1000000000.0, "مثال: 130000"), new FieldDef("cost_shock", "4. نسبة الزيادة الأخيرة في تكلفة الإحلال والخامات والشحن", "percent", "20", "%", true, 1.0, true, 300.0, "مثال: 20"), new FieldDef("tech_readiness", "5. آلية تحديث تكلفة المنتج والتسعير حالياً", "text", "تسعير يدوي على دفاتر الفواتير القديمة بدون معادلة BOM لحظية", "", false, 0, false, 0, "مثال: تسعير يدوي على دفاتر الفواتير القديمة بدون معادلة BOM لحظية") }
            ),
            new ToolDef(
                "porters_five",
                "التقييم الكامل لقوى بورتر الـ 5 وجاذبية الربحية",
                "قوى بورتر الخمسة لحماية هامش الربح (Porter's 5 Forces)",
                "Harvard Porter's 5-Forces Structural Profitability Radar",
                "Michael Porter's 5 Competitive Forces Industry Profitability Model",
                "قيّم القوى الخمس في سوقك من 1 (ضغط ضعيف مريح لك) إلى 10 (ضغط عنيف يهدد ربحك): الموردين، حرق أسعار المنافسين، مساومة المشترين، البدائل، وسهولة دخول منافسين جدد، واكتب ميزتك الدفاعية.",
                "لتشخيص ليه هامش الربح مضغوط في مجالك، وتحديد أي قوة من الخمسة هي الأخطر وكيف تبني خندقاً دفاعياً يحمي تسعيرك.",
                "تاجر قطع غيار (موردين 7 • منافسة 8 • مشترين 6 • بدائل 4 • دخول جدد 6 = ضغط 62%): التقرير يحدد أخطر قوتين وخطة فك الاعتماد على المورد الوحيد.",
                "porters_five",
                new FieldDef[] { new FieldDef("supplier_pressure", "1. قوة تحكم الموردين في الأسعار والتوريد (1 ضعيف — 10 تحكم كامل)", "score10", "7", "من 10", true, 1.0, true, 10.0, "مثال: 7"), new FieldDef("rivalry_score", "2. شدة المنافسة وحرق الأسعار في السوق (1 هادئة — 10 حرب أسعار)", "score10", "8", "من 10", true, 1.0, true, 10.0, "مثال: 8"), new FieldDef("buyer_power", "3. قوة ضغط ومساومة العملاء على السعر والآجل (1 — 10)", "score10", "6", "من 10", true, 1.0, true, 10.0, "مثال: 6"), new FieldDef("substitutes_threat", "4. تهديد البدائل الأرخص أو تغير عادة الشراء (1 — 10)", "score10", "4", "من 10", true, 1.0, true, 10.0, "مثال: 4"), new FieldDef("new_entrants", "5. سهولة دخول منافسين جدد بنفس مجالك (1 صعب — 10 سهل جداً)", "score10", "6", "من 10", true, 1.0, true, 10.0, "مثال: 6"), new FieldDef("unique_value", "6. الخندق الدفاعي أو الميزة التي تربط العميل بك غير السعر", "text", "توافر الأصناف الأصلية فوراً مع ضمان استبدال وفحص فني موثق", "", false, 0, false, 0, "مثال: توافر الأصناف الأصلية فوراً مع ضمان استبدال وفحص فني موثق") }
            ),
            new ToolDef(
                "lean_canvas",
                "معادلة اختبار المشروع الرشيق في 14 يوماً قبل تجميد السيولة",
                "اللوحة الرشيقة واختبار الجدوى السريع (Lean Startup Canvas)",
                "Ash Maurya Lean Canvas & Pilot Break-Even Validator",
                "Ash Maurya Lean Canvas + Pilot Experiment Break-Even Gate",
                "حدد المشكلة رقم 1، وأبسط حل عملي، وميزتك التنافسية، وسعر البيع للعميل في التجربة، وميزانية اختبار السوق لمدة 14 يوماً، وعدد العملاء المستهدف التواصل معهم.",
                "قبل صرف تحويشة عمرك في ديكورات أو بضاعة أو برمجة كبيرة؛ عشان تحسب كام عميل دافع في تجربة 14 يوم يثبت إن الفكرة مربحة وتستحق التوسع.",
                "خدمة حجز ومتابعة للعيادات بسعر 750 ج.م وميزانية تجربة 2,250 ج.م بالتواصل مع 35 عيادة: تحتاج 3 عملاء فقط لتغطية التجربة (تحويل 8.6%) وأي عميل إضافي إثبات ربح صافي!",
                "lean_canvas",
                new FieldDef[] { new FieldDef("top_problem", "1. المشكلة الحادة رقم 1 عند شريحتك", "text", "ضياع حجوزات العيادات والمراكز وتأخر تحصيل الاشتراكات", "", false, 0, false, 0, "مثال: ضياع حجوزات العيادات والمراكز وتأخر تحصيل الاشتراكات"), new FieldDef("simple_solution", "2. أبسط حل عملي جاهز للبيع هذا الأسبوع", "text", "صفحة حجز سريعة + تأكيد وتذكير تلقائي على واتساب للمرضى", "", false, 0, false, 0, "مثال: صفحة حجز سريعة + تأكيد وتذكير تلقائي على واتساب للمرضى"), new FieldDef("unfair_edge", "3. الميزة الخاصة التي يصعب تقليدها (خبرة / شبكة علاقات)", "text", "علاقة مباشرة وسابقة ثقة مع 35 عيادة ومركز في المنطقة", "", false, 0, false, 0, "مثال: علاقة مباشرة وسابقة ثقة مع 35 عيادة ومركز في المنطقة"), new FieldDef("pilot_price_egp", "4. سعر بيع النسخة الأولية للعميل الواحد", "currency", "750", "ج.م", true, 20.0, true, 1000000000.0, "مثال: 750"), new FieldDef("test_budget_egp", "5. ميزانية تجربة اختبار السوق لمدة 14 يوماً", "currency", "2250", "ج.م", true, 100.0, true, 1000000000.0, "مثال: 2250"), new FieldDef("outreach_leads", "6. عدد العملاء المستهدف عرض التجربة عليهم مباشرة", "int", "35", "عميل مستهدف", true, 5.0, true, 100000000.0, "مثال: 35") }
            ),
            new ToolDef(
                "bmc",
                "هندسة نموذج العمل ونسبة الإيراد المتكرر وصافي الربح",
                "نموذج العمل التجاري واقتصاديات الاستدامة (Business Model Canvas)",
                "Osterwalder BMC & Recurring-Revenue Sustainability Engine",
                "Osterwalder 9-Block BMC + Recurring Revenue & Operating Leverage Ratio",
                "دخّل القيمة المقدمة، وقنوات البيع، ونموذج الإيراد، والإيراد الشهري المستهدف، ومتوسط قيمة العميل، والمصاريف الثابتة الشهرية المقدرة، ونسبة الإيراد المتكرر منه (%).",
                "لبناء أو مراجعة هيكل شركتك بحيث لا تعتمد على البيعة الواحدة المجهدة كل شهر، بل تبني إيراداً متكرراً يغطي مصاريفك الثابتة تلقائياً.",
                "شركة تستهدف 60,000 ج.م إيراد شهري بمصاريف ثابتة 18,000 ج.م ومتوسط عميل 2,000 ج.م ونسبة إيراد متكرر 40%: الإيراد المتكرر وحده (24,000 ج.م) يغطي 133% من المصاريف الثابتة!",
                "bmc",
                new FieldDef[] { new FieldDef("value_prop", "1. القيمة المحورية التي يدفع العميل مقابلها", "text", "أنظمة تشغيل ومخازن أوفلاين تمنع العجز وتشتغل على أضعف جهاز", "", false, 0, false, 0, "مثال: أنظمة تشغيل ومخازن أوفلاين تمنع العجز وتشتغل على أضعف جهاز"), new FieldDef("channels", "2. قنوات الوصول والبيع وإغلاق الصفقات", "text", "الموقع الرسمي + البرامج التشخيصية المجانية + مبيعات واتساب المباشرة", "", false, 0, false, 0, "مثال: الموقع الرسمي + البرامج التشخيصية المجانية + مبيعات واتساب المباشرة"), new FieldDef("revenue_model", "3. هيكل تحصيل الإيراد (تأسيس + اشتراك صيانة/دعم دوري)", "text", "دفعة ترخيص وتأسيس + عقد صيانة وتحديثات شهري/سنوي", "", false, 0, false, 0, "مثال: دفعة ترخيص وتأسيس + عقد صيانة وتحديثات شهري/سنوي"), new FieldDef("target_rev_egp", "4. الإيراد الشهري المستهدف للنموذج", "currency", "60000", "ج.م", true, 1000.0, true, 1000000000.0, "مثال: 60000"), new FieldDef("avg_client_rev_egp", "5. متوسط الإيراد المحصّل من العميل الواحد", "currency", "2000", "ج.م", true, 50.0, true, 1000000000.0, "مثال: 2000"), new FieldDef("fixed_cost_egp", "6. إجمالي التكاليف الثابتة الشهرية لتشغيل النموذج", "currency", "18000", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 18000"), new FieldDef("recurring_share_pct", "7. نسبة الإيراد المتكرر المستمر (اشتراكات/عقود تجديد) من الإجمالي", "percent", "40", "%", true, 0.0, true, 100.0, "مثال: 40") }
            ),
            new ToolDef(
                "bcg",
                "تحرير السيولة المجمدة في المخزون ومضاعفة دوران الكاش",
                "مصفوفة BCG لتحليل المخزون وتحرير السيولة الراكدة",
                "BCG Portfolio & Dead-Stock Cash Liberation Analyzer",
                "Boston Consulting Group (BCG) Matrix & Inventory Turnover Economics",
                "دخّل الأصناف النجمية سريعة الدوران، وإجمالي قيمة المخزون الحالي، وقيمة البضاعة الراكدة (> 60 يوماً)، وإجمالي عدد الأصناف (SKUs)، وهامش ربح الأصناف السريعة (%).",
                "لما تكون فلوسك كلها محبوسة في بضاعة على الرفوف ومش لاقي سيولة كاش تشتري بيها النواقص السريعة اللي الزبون بيدخل يسأل عليها ويمشي!",
                "مخزن قيمته 200,000 ج.م منه 45,000 ج.م رواكد (22.5%) وهامش النواقص السريعة 25%: تصفية الرواكد بخصم دمج يحرر 36,000 ج.م كاش تولّد +27,000 ج.م أرباحاً إضافية في 3 دورات!",
                "bcg",
                new FieldDef[] { new FieldDef("star_item", "1. الأصناف النجمية الأسرع دوراناً وطلباً نقدياً (Stars & Cash Cows)", "text", "الأصناف الاستهلاكية اليومية وقطع الغيار سريعة السحب", "", false, 0, false, 0, "مثال: الأصناف الاستهلاكية اليومية وقطع الغيار سريعة السحب"), new FieldDef("total_inventory_egp", "2. إجمالي قيمة المخزون الحالي بسعر التكلفة", "currency", "200000", "ج.م", true, 1000.0, true, 1000000000.0, "مثال: 200000"), new FieldDef("dead_stock_egp", "3. قيمة البضاعة الراكدة التي لم تتحرك منذ أكثر من 60 يوماً", "currency", "45000", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 45000"), new FieldDef("sku_count", "4. إجمالي عدد الأصناف المسجلة (SKUs)", "int", "450", "صنف", true, 2.0, true, 100000000.0, "مثال: 450"), new FieldDef("fast_margin_pct", "5. متوسط هامش الربح في الأصناف النجمية سريعة الدوران", "percent", "25", "%", true, 3.0, true, 90.0, "مثال: 25") }
            ),
            new ToolDef(
                "raci",
                "مصفوفة الحوكمة الكاملة R-A-C-I للشركات والمصانع العائلية",
                "مصفوفة المسؤوليات وحوكمة الشركات العائلية (Full RACI Matrix)",
                "R-A-C-I Organizational Governance & Family-Business Shield",
                "PMI RACI Governance Framework (Responsible • Accountable • Consulted • Informed)",
                "دخّل العملية الحساسة، والمنفّذ المباشر يومياً (R)، وصاحب الاعتماد الوحيد (A)، والمستشار الفني/المحاسبي (C)، ومن يُبلّغ بالتقرير الآلي (I)، وعدد مرات التداخل أو الخطأ أسبوعياً.",
                "في الشركات والمصانع العائلية («الحاج والأخوات والشركاء») أو الفرق المتداخلة لمنع الإحراج وجملة «افتكرت فلان راجعها» وفصل التنفيذ عن الاعتماد.",
                "صرف الخامات وتقفيل الخزنة كان يتكرر فيه 4 أخطاء وتداخلات أسبوعياً: بتثبيت مصفوفة R-A-C-I الكاملة على 4 مراحل تشغيلية يتحول العتاب الشخصي إلى تقرير رقمي محايد.",
                "raci",
                new FieldDef[] { new FieldDef("core_process", "1. العملية الحساسة التي يحدث فيها تداخل أو إحراج", "text", "صرف الخامات للتشغيل وجرد المخزن وتقفيل حسابات اليومية", "", false, 0, false, 0, "مثال: صرف الخامات للتشغيل وجرد المخزن وتقفيل حسابات اليومية"), new FieldDef("doer_role", "2. المنفّذ المباشر بيده يومياً (Responsible — R)", "text", "أمين المخزن ومسؤول استلام الوردية", "", false, 0, false, 0, "مثال: أمين المخزن ومسؤول استلام الوردية"), new FieldDef("owner_role", "3. صاحب القرار والمحاسبة النهائي الوحيد (Accountable — A)", "text", "المدير العام / الحاج (شخص واحد فقط لا غير)", "", false, 0, false, 0, "مثال: المدير العام / الحاج (شخص واحد فقط لا غير)"), new FieldDef("consulted_role", "4. من يُستشار فنياً أو محاسبياً قبل القرارات الاستثنائية (Consulted — C)", "text", "محاسب التكاليف أو مهندس الإنتاج", "", false, 0, false, 0, "مثال: محاسب التكاليف أو مهندس الإنتاج"), new FieldDef("informed_role", "5. من يصله التقرير الآلي المختصر للاطلاع بدون تدخل يومي (Informed — I)", "text", "الشركاء في العائلة ومدير المشتريات", "", false, 0, false, 0, "مثال: الشركاء في العائلة ومدير المشتريات"), new FieldDef("weekly_conflicts", "6. عدد مرات التداخل أو تضارب الأوامر أو الأخطاء أسبوعياً حالياً", "int", "4", "واقعة/أسبوع", true, 0.0, true, 100.0, "مثال: 4") }
            ),
            new ToolDef(
                "risk_matrix",
                "التقييم الكمي للمخاطر EMV وسقف تكلفة الوقاية",
                "مصفوفة تقييم المخاطر والقيمة المالية المتوقعة (Risk & EMV Matrix)",
                "5×5 Risk Heat Matrix & Expected Monetary Value (EMV) Engine",
                "ISO 31000 5×5 Risk Matrix & PMI Expected Monetary Value (EMV) Analysis",
                "دخّل الخطر التشغيلي أو المالي، واحتمال حدوثه (1–5)، وشدة أثره (1–5)، والخسارة المالية في الواقعة الواحدة، وتكلفة الحل الوقائي المقترح لمرة واحدة أو سنوياً.",
                "لحساب التكلفة الحقيقية للكوارث المحتملة (انقطاع الإنترنت عن الكاشير، تلف جهاز الحسابات بدون باك أب، غياب موظف وحيد، تعطل مورد) ومقارنتها بتكلفة الوقاية.",
                "خطر توقف البيع أو ضياع الداتا (احتمال 4 × أثر 5 = 20/25 حرج) بخسارة 15,000 ج.م للواقعة وتكلفة حماية أوفلاين + باك أب 3,500 ج.م: الوقاية توفر 88% من الخسارة المتوقعة سنوياً!",
                "risk_matrix",
                new FieldDef[] { new FieldDef("risk_name", "1. توصيف الخطر التشغيلي أو المالي المحتمل", "text", "انقطاع الإنترنت وقت الذروة أو تلف هارد الحسابات بدون نسخ احتياطي مشفر", "", false, 0, false, 0, "مثال: انقطاع الإنترنت وقت الذروة أو تلف هارد الحسابات بدون نسخ احتياطي مشفر"), new FieldDef("likelihood_1_5", "2. احتمالية الحدوث (1 نادر سنوياً — 5 متكرر شهرياً)", "score5", "4", "من 5", true, 1.0, true, 5.0, "مثال: 4"), new FieldDef("impact_1_5", "3. شدة الأثر عند الوقوع (1 بسيط — 5 يشل التشغيل تماماً)", "score5", "5", "من 5", true, 1.0, true, 5.0, "مثال: 5"), new FieldDef("loss_if_hit_egp", "4. الخسارة المالية المقدرة في الواقعة الواحدة", "currency", "15000", "ج.م", true, 100.0, true, 1000000000.0, "مثال: 15000"), new FieldDef("mitigation_cost_egp", "5. تكلفة الحل الوقائي الجذري (نظام أوفلاين / باك أب / بديل)", "currency", "3500", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 3500") }
            ),
            new ToolDef(
                "operations_plan",
                "حساب تكلفة الوقت المهدر وفروق الورديات في المحلات والفروع",
                "تدقيق كفاءة التشغيل اليومي ونقاط البيع (POS & Operations Audit)",
                "POS & Daily Operations Efficiency & Leakage Auditor",
                "Lean Retail Operations Audit (Cycle Time • Shift Variance • Labor Recovery)",
                "دخّل عدد الفروع/نقاط البيع، ومتوسط الفواتير اليومية للفرع، والساعات المهدرة يومياً في الجرد وتقفيل الدرج اليدوي، ومتوسط تكلفة ساعة العمل، ومتوسط فرق/عجز الجرد الشهري.",
                "للسوبرماركت والمحلات والصيدليات والمخازن التي تعاني من بطء الفواتير وقت الزحمة، وسهر ساعتين كل ليلة في مطابقة الدرج مع فروق وعجز متكرر.",
                "فرعان × 140 فاتورة يومياً × ساعتين هدر يومي بتكلفة ساعة 60 ج.م وعجز شهري 3,200 ج.م: الهدر السنوي الخفي يتخطى 113,000 ج.م يمكن استرداد 90% منه بنظام باركود أوفلاين!",
                "operations_plan",
                new FieldDef[] { new FieldDef("pos_count", "1. عدد نقاط البيع أو الفروع المشغلة", "int", "2", "نقطة بيع/فرع", true, 1.0, true, 500.0, "مثال: 2"), new FieldDef("daily_invoices", "2. متوسط عدد الفواتير اليومية لنقطة البيع الواحدة", "int", "140", "فاتورة/يوم", true, 1.0, true, 100000000.0, "مثال: 140"), new FieldDef("hours_wasted_day", "3. الساعات المهدرة يومياً لكل فرع في التقفيل والجرد اليدوي", "number", "2", "ساعة/يوم", true, 0.2, true, 16.0, "مثال: 2"), new FieldDef("hourly_cost_egp", "4. متوسط تكلفة ساعة العمل (راتب + إشراف)", "currency", "60", "ج.م", true, 10.0, true, 1000000000.0, "مثال: 60"), new FieldDef("monthly_shrinkage_egp", "5. متوسط فروق الدرج أو عجز الجرد الشهري غير المفسر", "currency", "3200", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 3200") }
            ),
            new ToolDef(
                "gantt",
                "تقسيم الإطلاق على مراحل زمنية صارمة بدون تأجيل",
                "مخطط جانت الزمني للإطلاق المنضبط (Rapid Gantt Roadmap)",
                "Critical-Path Rapid Launch Gantt Planner",
                "Critical-Path Milestone Scheduling & Cost-of-Delay Control",
                "دخّل المشروع المطلوب إطلاقه، وعدد الأسابيع المستهدفة للإطلاق، وأكبر عنق زجاجة يعطل التنفيذ، وعدد أفراد فريق الإطلاق، وتكلفة التأخير لكل أسبوع إضافي (دخل ضائع).",
                "لما إطلاق نظام أو فرع أو متجر يفضل يتأجل من شهر لشهر بسبب محاولة عمل كل حاجة 100% دفعة واحدة قبل فتح الباب للبيع.",
                "إطلاق سيستم مخازن ومتجر خلال 3 أسابيع بفريق فردين وتكلفة تأخير 9,000 ج.م لكل أسبوع: التقرير يقسم الجدول لـ 4 محطات زمنية حرجة ويحسب تكلفة التلكؤ.",
                "gantt",
                new FieldDef[] { new FieldDef("launch_what", "1. المشروع أو النظام المطلوب إطلاقه فعلياً", "text", "تشغيل سيستم المخازن والكاشير الأوفلاين + قناة الطلب على واتساب", "", false, 0, false, 0, "مثال: تشغيل سيستم المخازن والكاشير الأوفلاين + قناة الطلب على واتساب"), new FieldDef("weeks_avail", "2. المدة الزمنية المستهدفة للإطلاق الحي (بالأسابيع)", "int", "3", "أسبوع", true, 1.0, true, 52.0, "مثال: 3"), new FieldDef("bottleneck", "3. أكبر عنق زجاجة يعطل الإطلاق عادةً", "text", "انتظار جرد وتصوير وإدخال جميع الأصناف الـ 500 دفعة واحدة قبل البدء", "", false, 0, false, 0, "مثال: انتظار جرد وتصوير وإدخال جميع الأصناف الـ 500 دفعة واحدة قبل البدء"), new FieldDef("team_count", "4. عدد الأفراد المخصصين لتنفيذ الإطلاق", "int", "2", "فرد", true, 1.0, true, 100.0, "مثال: 2"), new FieldDef("weekly_delay_cost_egp", "5. الربح الضائع أو التكلفة المقدرة لكل أسبوع تأخير في الإطلاق", "currency", "9000", "ج.م", true, 0.0, true, 1000000000.0, "مثال: 9000") }
            ),
            new ToolDef(
                "balanced_scorecard",
                "مؤشر صحة الشركة الموزون من 100% عبر 4 محاور",
                "بطاقة الأداء المتوازن وتشخيص عنق الزجاجة المؤسسي (Balanced Scorecard)",
                "Kaplan & Norton 4-Perspective Balanced Scorecard",
                "Harvard Kaplan & Norton 4-Pillar Balanced Scorecard + E-Myth Founder Dependency",
                "قيّم شركتك بصراحة من 1 إلى 10 في الـ 4 محاور الرسمية (الماليات • العملاء • العمليات الداخلية • السيستم والفريق)، ودخّل ساعات عمل المؤسس يومياً في التفاصيل الروتينية.",
                "لكشف الحلقة الأضعف التي تسجن نمو الشركة وتجعل المؤسس يعمل 14 ساعة يومياً كموظف إطفاء حرائق بدل قيادة التوسع.",
                "شركة (الماليات 5 • العملاء 7 • التشغيل 4 • السيستم 3) والمؤسس يعمل 12 ساعة يومياً: المؤشر 47.5% ويكشف خطر الاعتماد الفردي ويضع خطة تحرير 25 ساعة أسبوعياً للمؤسس.",
                "balanced_scorecard",
                new FieldDef[] { new FieldDef("fin_score", "1. المحور المالي: وضوح صافي الربح والسيولة والتكاليف لحظياً (1 — 10)", "score10", "5", "من 10", true, 1.0, true, 10.0, "مثال: 5"), new FieldDef("cust_score", "2. محور العملاء: سرعة الاستجابة والرضا وتكرار الشراء (1 — 10)", "score10", "7", "من 10", true, 1.0, true, 10.0, "مثال: 7"), new FieldDef("ops_score", "3. محور العمليات: انضباط المخزن والتوريد والفواتير بلا هالك (1 — 10)", "score10", "4", "من 10", true, 1.0, true, 10.0, "مثال: 4"), new FieldDef("team_score", "4. محور السيستم والفريق: استمرار الشغل بكفاءة لو غبت أسبوعاً (1 — 10)", "score10", "3", "من 10", true, 1.0, true, 10.0, "مثال: 3"), new FieldDef("founder_hours_day", "5. عدد ساعات انشغال المؤسس يومياً في مهام تشغيلية روتينية", "number", "12", "ساعة/يوم", true, 1.0, true, 20.0, "مثال: 12") }
            )
            };
        }

        [STAThread]
        public static int Main(string[] args)
        {
            var catalog = BuildCatalog();
            if (args != null && args.Length >= 2 && args[0] == "--screenshot")
            {
                var win = new MainWindow(catalog);
                win.SaveAuthenticScreenshot(args[1]);
                return 0;
            }
            if (args != null && args.Length >= 1 && args[0] == "--self-test")
            {
                foreach (var t in catalog)
                {
                    // 1. Valid defaults must pass validation and produce full executive report (4 KPIs + Table + Roadmap)
                    var validMap = new Dictionary<string, string>();
                    foreach (var f in t.Fields) validMap[f.Key] = f.DefaultVal;
                    Dictionary<string, double> numV;
                    Dictionary<string, string> strV;
                    List<ValidationIssue> issues;
                    if (!InputValidator.Validate(t, validMap, out numV, out strV, out issues))
                    {
                        Console.Error.WriteLine("VALID_FAILED:" + t.Id + ":" + (issues.Count > 0 ? issues[0].Message : ""));
                        return 2;
                    }
                    var rep = ReportCalculator.Compute(t, numV, strV);
                    if (rep == null || rep.Kpis.Count < 4 || rep.TableRows.Count < 2 || rep.ActionSteps.Count < 3 || string.IsNullOrEmpty(rep.ExecSummary))
                    {
                        Console.Error.WriteLine("REPORT_INCOMPLETE:" + t.Id);
                        return 3;
                    }

                    // 2. Empty inputs MUST fail validation (no silent fallback!)
                    var emptyMap = new Dictionary<string, string>();
                    if (InputValidator.Validate(t, emptyMap, out numV, out strV, out issues) || issues.Count == 0)
                    {
                        Console.Error.WriteLine("EMPTY_NOT_CAUGHT:" + t.Id);
                        return 4;
                    }

                    // 3. Garbage non-numeric text in numeric fields MUST fail validation!
                    var badMap = new Dictionary<string, string>(validMap);
                    foreach (var f in t.Fields)
                    {
                        if (f.Type != "text")
                        {
                            badMap[f.Key] = "كلام_غلط_abc";
                            if (InputValidator.Validate(t, badMap, out numV, out strV, out issues))
                            {
                                Console.Error.WriteLine("BAD_NUM_NOT_CAUGHT:" + t.Id + ":" + f.Key);
                                return 5;
                            }
                            break;
                        }
                    }
                }
                Console.WriteLine("SELF_TEST_OK:" + catalog.Length);
                return 0;
            }

            var app = new Application();
            app.Run(new MainWindow(catalog));
            return 0;
        }
    }
}
