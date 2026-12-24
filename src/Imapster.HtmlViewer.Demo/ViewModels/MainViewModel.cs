using CommunityToolkit.Mvvm.ComponentModel;

namespace Imapster.HtmlViewer.Demo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _html = TryLoadShowcaseHtml() ?? DefaultHtml;

    private const string ShowcaseFileName = "showcase.html";

    private const string DefaultHtml =
        """
        <html><head><meta http-equiv="Content-Type" content="text/html; charset=UTF-8"></head><body dir="auto"><div><br></div><div><br></div><div><br></div><div><br></div><div id="composer_signature"><div style="font-size:14px;color:#909090" dir="auto">Verzonden vanaf mijn Galaxy</div></div><div><br></div><div><br></div><div align="left" dir="auto" style="font-size:100%;color:#000000"><div>-------- Oorspronkelijk bericht --------</div><div>Van: Nikki &lt;contributie@nikki.nl&gt; </div><div>Datum: 06-10-2026  09:11  (GMT+01:00) </div><div>Aan: dzs@annegitte.nl </div><div>Onderwerp: Uw volgende betaling staat klaar </div><div><br></div></div><p><span style="font-size: small;">Uw aankomende betaaltermijn voor DZS NECK</span></p>
        <table border="0" cellpadding="0" cellspacing="0" style="background-color:#f6f6f6; border-collapse:separate; mso-table-lspace:0pt; mso-table-rspace:0pt; width:100%" class="body">
            <tbody>
                <tr>
                    <td style="vertical-align:top">&nbsp;</td>
                    <td style="vertical-align:top; width:580px">
                    <div style="box-sizing: border-box; display: block; Margin: 0 auto; max-width: 580px; padding: 10px;" class="content"><span style="color: transparent;">Belangrijk bericht!</span>
                    <table style="background:#fff; border-collapse:separate; border-radius:3px; mso-table-lspace:0pt; mso-table-rspace:0pt; width:100%" class="main">
                        <tbody>
                            <tr>
                                <td style="vertical-align:top">
                                <table style="max-width:600px;width:100%;background:#fff;border-radius:12px;overflow:hidden;" align="center" border="0" cellspacing="0" cellpadding="0" role="presentation">
                                    <tbody>
                                        <tr>
                                            <td style="padding:24px 24px 0;text-align:center;"><img src="https://mijn.nikki-online.nl/images/logo_nikki_2022.jpg" onmouseover="imageMousePointerUpdate(true)" onmouseout="imageMousePointerUpdate(false)"></td>
                                        </tr>
                                        <tr>
                                            <td style="padding:16px 24px 0;font:16px/1.6 Arial,sans-serif;color:#222;">
                                            <p style="margin:0 0 8px;">Beste Wilmans, F.R.C. (Fender) of ouder/verzorger,</p>
                                            <p style="margin:0;"><strong>Lidnummer:</strong> SXLC51P</p>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:8px 24px;font:16px/1.6 Arial,sans-serif;color:#222;">
                                            <p style="margin:0;">Uw volgende betaling voor <strong>DZS NECK</strong> staat klaar.           Zo kunt u deze termijn snel en eenvoudig afronden via iDEAL.</p>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:12px 24px 0;">
                                            <div style="background:#fff7f1;border:1px solid #f6d3b4;border-radius:10px;padding:16px;">
                                            <p style="margin:0 0 6px;"><strong>Uw volgende betaling</strong></p>
                                            <p style="margin:0 0 12px;">De volgende termijn staat gepland binnen <strong>5&nbsp;dagen</strong>.             Fijn als u deze tijdig kunt afronden.</p>
                                            <p style="margin:0;"><a style="display:inline-block;background:#f47b20;color:#fff;text-decoration:none;font-weight:bold;border-radius:8px;padding:12px 20px;" href="https://betaal.nikki-online.nl/mPnWnnsncDNs">               Betaal deze termijn van €48,81 via iDEAL             </a></p>
                                            </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:16px 24px 0;font:16px/1.6 Arial,sans-serif;color:#222;">
                                            <p style="margin:0 0 6px;"><strong>Overzicht van uw betaling</strong></p>
                                            <p style="margin:0 0 6px;">Totaal: € 195,25 &nbsp;|&nbsp; Reeds betaald: € 0,00 &nbsp;|&nbsp; Nog te betalen: € 195,25</p>
                                            <table style="width:100%;border-collapse:collapse;" border="0" cellspacing="0" cellpadding="0" role="presentation">
                                                <tbody>
                                                    <tr>
                                                        <td style="padding:8px 0;border-bottom:1px solid #e5e7eb;"><strong>Omschrijving</strong></td>
                                                        <td style="padding:8px 0;border-bottom:1px solid #e5e7eb;text-align:right;"><strong>Bedrag</strong></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="padding:8px 0;">Contributie seizoen 2026-2026 DZS<br></td>
                                                        <td style="padding:8px 0;text-align:right;">177,50<br></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="padding:8px 0;">Servicekosten NIKKI</td>
                                                        <td style="padding:8px 0;text-align:right;">€ 17,75</td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                            <div style="margin-top:8px;"><table cellspacing="0" cellpadding="0" width="16cm" style="width:16cm"><tbody><tr style="'font-weight:"><td style="width:4cm;" width="4cm">Termijn</td><td style="width:4cm; text-align:right;">Te betalen bedrag</td><td style="width:4cm; text-align:right;">Voldaan</td><td style="width:4cm; text-align:right;">Betaaldatum</td></tr><tr><td style="width:4cm;" width="4cm">Termijn 1</td><td style="width:4cm; text-align:right;">€&nbsp;48,81</td><td style="width:4cm; text-align:right;">€&nbsp;0,00</td><td style="width:4cm; text-align:right;">11-09-2026</td></tr><tr><td style="width:4cm;" width="4cm">Termijn 2</td><td style="width:4cm; text-align:right;">€&nbsp;48,81</td><td style="width:4cm; text-align:right;">€&nbsp;0,00</td><td style="width:4cm; text-align:right;">11-10-2026</td></tr><tr><td style="width:4cm;" width="4cm">Termijn 3</td><td style="width:4cm; text-align:right;">€&nbsp;48,81</td><td style="width:4cm; text-align:right;">€&nbsp;0,00</td><td style="width:4cm; text-align:right;">11-11-2026</td></tr><tr><td style="width:4cm;" width="4cm">Termijn 4</td><td style="width:4cm; text-align:right;">€&nbsp;48,82</td><td style="width:4cm; text-align:right;">€&nbsp;0,00</td><td style="width:4cm; text-align:right;">11-12-2026</td></tr></tbody></table></div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:16px 24px 0;font:16px/1.6 Arial,sans-serif;color:#222;">
                                            <p style="margin:0 0 4px;">Met vriendelijke groet,</p>
                                            <p style="margin:0;"><strong><span style="color:#f47b20;">Team NIKKI</span></strong></p>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:8px 24px 0;font:16px/1.6 Arial,sans-serif;color:#222;">
                                            <table style="font:16px/1.6 Arial,sans-serif;color:#222;" border="0" cellspacing="0" cellpadding="0" role="presentation">
                                                <tbody>
                                                    <tr>
                                                        <td style="padding-right:8px;vertical-align:top;">Chat:</td>
                                                        <td><a style="color:#f47b20;text-decoration:underline;" href="https://share.chatling.ai/s/uWRm91jl4G8z6Gh">open de chat</a></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="padding-right:8px;vertical-align:top;">Bellen:</td>
                                                        <td><a style="color:#f47b20;text-decoration:underline;" href="tel:0345745980">0345-745980</a></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="padding-right:8px;vertical-align:top;">E-mail:</td>
                                                        <td><a style="color:#f47b20;text-decoration:underline;" href="mailto:contributie@nikki.nl">contributie@nikki.nl</a></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="padding-right:8px;vertical-align:top;">Website:</td>
                                                        <td><a style="color:#f47b20;text-decoration:underline;" href="https://www.nikki.nl">www.nikki.nl</a></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <div style="clear: both; padding-top: 10px; text-align: center; width: 100%;" class="footer"><span style="font-size: small;"><span style="font-family: Arial;">&nbsp;</span></span></div>
                    </div>
                    </td>
                    <td style="vertical-align:top">&nbsp;</td>
                </tr>
            </tbody>
        </table>
        <p>&nbsp;</p></body></html>
        """;

    private static string? TryLoadShowcaseHtml()
    {
        try
        {
            foreach (var directory in CandidateDirectories())
            {
                var path = Path.Combine(directory, ShowcaseFileName);
                if (File.Exists(path))
                {
                    return File.ReadAllText(path);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Unreadable showcase file: fall back to the built-in sample.
        }

        return null;
    }

    private static IEnumerable<string> CandidateDirectories()
    {
        yield return Directory.GetCurrentDirectory();

        // Walk up from the output folder so the demo finds showcase.html in
        // the project directory no matter how the app was started.
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        for (var depth = 0; directory is not null && depth < 10; depth++)
        {
            yield return directory.FullName;
            directory = directory.Parent;
        }
    }
}
