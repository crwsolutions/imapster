using CommunityToolkit.Mvvm.ComponentModel;

namespace Imapster.HtmlViewer.Demo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _html =
        """
        <!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
        <html xmlns="http://www.w3.org/1999/xhtml" xmlns:v="urn:schemas-microsoft-com:vml"
              xmlns:o="urn:schemas-microsoft-com:office:office">
        <head>
            <title>

                There's an issue with your Finance Planner (iOS) submission.
            </title>
            <meta name="viewport" content="width=device-width">
            <meta http-equiv="content-type" content="text/html;charset=utf-8">

        </head>
        <body style="-ms-text-size-adjust:100%; -webkit-text-size-adjust:100%; background-color:#ffffff; color:#333333; font-family:system,-apple-system,-webkit-system-font,SFNSText,'Segoe UI','Helvetica Neue',Helvetica,Arial,sans-serif; -webkit-font-smoothing:antialiased; font-size:17px; line-height:24px; margin:0; min-width:100%; padding:0; text-align:left; width:100% !important;">
        <style>
            @media only screen {
                a:hover {
                    color: #0088cc;
                    text-decoration: underline !important;
                }

                a:active {
                    color: #0088cc !important;
                }

                a:visited {
                    color: #0088cc !important;
                }

                body * {
                    font-family: system, -apple-system, -webkit-system-font, SFNSText, 'Segoe UI', 'Helvetica Neue', Helvetica, Arial, sans-serif !important;
                    -webkit-font-smoothing: antialiased !important;
                }
            }

            @media (max-width: 480px) {
                .row-content p,
                .row-content p * {
                    font-weight: 400;
                }
            }

            @media (max-width: 720px) {
                table.body {
                    min-width: 320px !important;
                }

                table.body [class="section"] {
                    background-color: transparent !important;
                    width: 90% !important;
                }

                table.body .container {
                    width: 100% !important;
                }

                table.body .copy-container {
                    width: 90% !important;
                }
            }

            @media only screen and (max-width: 320px) {
                table.body {
                    min-width: 280px !important;
                }
            }

            @media (max-width: 720px) {
                .logo-container {
                    width: 90% !important;
                    margin: 0 auto !important;
                    text-align: left !important;
                }
            }

            @media (max-width: 720px) {
                table.header {
                    width: 100% !important;
                }
            }

            @media (max-width: 720px) {
                .footer-wrapper .footer .container {
                    background-color: transparent !important;
                }
            }

            @media (max-width: 720px) {
                .footer-wrapper .router-links p, .footer-wrapper .router-links td, .footer-wrapper .router-links span {
                    font-size: 11px !important;
                    line-height: 11px !important;
                }
            }

            @media (max-width: 720px) {
                .footer-wrapper .sosumi p {
                    text-align: left !important;
                }
            }

            @media (max-width: 720px) {
                .footer-wrapper .sosumi .copy-container {
                    margin: 15px auto 15px !important;
                }
            }

            @media (max-width: 480px) {
                .footer-wrapper .router-links .copy-container {
                    margin: 15px auto 13px !important;
                    width: 90%;
                }

                .footer-wrapper .router-links .copy-container .router-link-phone ~ .router-link-pipe {
                    display: none;
                }

                .footer-wrapper .router-links .copy-container .router-link-app {
                    white-space: nowrap !important;
                    display: block !important;
                    padding: 14px 0 0 !important;
                    border-top: 1px solid #d6d6d6 !important;
                    width: 100% !important;
                    margin: 14px auto 0 !important;
                }
            }

        </style>
        <table role="presentation" class="body"
               style="border-collapse:collapse; border-spacing:0; color:#333333; font-family:system,-apple-system,-webkit-system-font,SFNSText,'Segoe UI','Helvetica Neue',Helvetica,Arial,sans-serif; -webkit-font-smoothing:antialiased; font-size:17px; height:100%; line-height:24px; margin:0; width:600px; padding:0; text-align:left; vertical-align:top; width:100%;">
            <tr>
                <td align="center" valign="top">

                    <table role="presentation" class="section header" width="600" bgcolor="#ffffff"
                           style="background-color:#ffffff; border-collapse:collapse; border-spacing:0; margin:0; padding:0; text-align:inherit; vertical-align:top; width:600px;">
                        <tr>
                            <td>
                                <table role="presentation" class="container" align="center" width="600" bgcolor="#ffffff"
                                       style="background-color:#ffffff; border-collapse:collapse; border-spacing:0; margin:0; padding:0; text-align:inherit; vertical-align:top; width:600px;">
                                    <tr>
                                        <td class="logo" align="left" style="padding:24px 0 0; text-align:left;">
                                            <div class="logo-container" style="margin:0; text-align:left;">
                                                <div class="image image-apple-icon"><img
                                                        src="https://developer.apple.com/click/images/apple_icon_2x.png"
                                                        width="20" height="25" alt=""
                                                        style="-ms-interpolation-mode:bicubic; border:none; clear:both; outline:none; text-decoration:none; margin:0;">
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>

                    <table role="presentation" class="section" width="600" bgcolor="#fff"
                           style=" border-bottom:1px solid #e9e9e9; background-color:#fff; border-collapse:collapse; border-spacing:0; padding:0; margin:0 auto; text-align:inherit; vertical-align:top; width:600px;">
                        <tr height="44" style="height:44px;">
                            <td></td>
                        </tr>
                        <tr>
                            <td>

                                <table role="presentation" class="container" width="600" bgcolor="#fff"
                                       style="background-color:#fff; border-collapse:collapse; border-spacing:0; margin:0 auto; padding:0; text-align:inherit; vertical-align:top; width:600px;">
                                    <tr>
                                        <td>
                                            <div class="row-content">
                                                <p style="color: #333333; margin:0; padding:0; line-height:1.6em; font-size:17px; font-family:system,-apple-system,-webkit-system-font,SFNSText,'Segoe UI','Helvetica Neue',Helvetica,Arial,sans-serif; -webkit-font-smoothing:antialiased;">
                                                Hello Colin,
                                                <br/><br/>
                                                    Thank you for submitting your items for review. We noticed an issue with your submission that requires your attention.
                                                    <br/>
                                                </p>
                                                <p style="color:#333333; margin:0; padding:18px 0 0; line-height:1.6em; font-size:17px; font-family:'SF Pro Text','SF Pro Icons','Helvetica Neue',Helvetica,Arial,sans-serif; -webkit-font-smoothing:antialiased;">

                                                    Submitted:
                                                    Oct 20, 2026 at 04:28 AM Pacific Daylight Time
                                                    <br/>
                                                    Submitted by:
                                                    Colin Wilmans
                                                    <br/>
                                                    Number of items submitted:
                                                    1
                                                    <br/>

                                                    Submission ID:
                                                    bdc79e35-ec98-499e-93eb-288090ec4b52
                                                    <br/>
                                                    App Name:
                                                    Finance Planner
                                                    <br/>
                                                    <br/>
                                                </p>
                                                <p style="color: #333333; margin:0; padding:0; line-height:1.6em; font-size:17px; font-family:system,-apple-system,-webkit-system-font,SFNSText,'Segoe UI','Helvetica Neue',Helvetica,Arial,sans-serif; -webkit-font-smoothing:antialiased;">
                                                    We look forward
                                                    to working with you to resolve the issues with the following items:
                                                    <br/>
                                                </p>


                                                    <h3 style="color:#333333; margin:18px 0 0; padding:0; line-height:1.2em; font-size:17px; font-weight:600; font-family:'SF Pro Text','SF Pro Icons','Helvetica Neue',Helvetica,Arial,sans-serif; -webkit-font-smoothing:antialiased;">
                                                        App Version</h3>

                                                    <p style="color:#333333; margin:0; padding:0; line-height:1.6em; font-size:17px; font-family:'SF Pro Text','SF Pro Icons','Helvetica Neue',Helvetica,Arial,sans-serif; -webkit-font-smoothing:antialiased;">
                                                        2.5
                                                        for
                                                        iOS
                                                    </p>
































                                                    <table role="presentation" class="container" width="590" bgcolor="#fafafa"
                                                           style="background-color:#fafafa; border-radius:17px; border-collapse:collapse; border-spacing:0; margin:30px auto 0; padding:0; text-align:inherit; vertical-align:top; width:590px;">
                                                        <tr>
                                                            <td>
                                                                <div class="row-content" style="margin:30px">
                                                                    Hello, <br><br>Thank you for submitting an update to the app, Finance Planner, for review. We noticed some issues that require your attention. Please see below for additional information.<br><br>If you have any questions, we are here to help. Reply to this message in App Store Connect and let us know.<br><br><h3>Review Environment</h3>Submission ID: bdc79e35-ec98-499e-93eb-288090ec4b52<br>Review date: October 20, 2026<br>Review Device: iPad Air 11-inch (M3)<br>Version reviewed: 2.5 (58)<br><br><h3>Guideline 2.1(a) - Performance - App Completeness</h3><br><b>Issue Description</b><br><br>We were unable to review the app because it crashed on launch. We have attached detailed crash logs to help troubleshoot this issue.<br><br>Review device details: <br><br>- Device type: iPad Air 11-inch (M3) <br>- OS version: iPadOS 27.0.1<br><br><b>Next Steps</b><br><br>To address the crash in the app, follow these steps:<br><br>1. Fully symbolicate the crash report. See <a href="https://developer.apple.com/documentation/xcode/diagnosing_issues_using_crash_reports_and_device_logs/adding_identifiable_symbol_names_to_a_crash_report">Adding Identifiable Symbol Names to a Crash Report</a> for an explanation of the symbolication process.<br>2. Match the crash report to a common pattern. Based on the pattern, take specific actions to further investigate the crash. See <a href="https://developer.apple.com/documentation/xcode/diagnosing_issues_using_crash_reports_and_device_logs/identifying_the_cause_of_common_crashes">Identifying the Cause of Common Crashes</a>.<br>3. Test the app on a device to ensure that it now runs as expected.<br>4. Once the crash is addressed, create and submit a new build for review.<br><br>Note that users expect apps they download to function on all the devices where they are available. For example, apps that may be downloaded onto iPad devices should function as expected for iPad users. <br><br><b>Resources</b><br><br>- For additional information on crash reports, see <a href="https://developer.apple.com/documentation/xcode/diagnosing_issues_using_crash_reports_and_device_logs">Diagnosing Issues Using Crash Reports and Device Logs</a>.<br>- Learn more about <a href="https://developer.apple.com/help/app-review/before-submitting-for-review/test-compatible-devices">testing the app on compatible devices</a>.<br><h3>Support</h3>- Reply to this message in your preferred language if you need assistance. If you need additional support, use the <a href="https://developer.apple.com/contact/topic/#!/topic/select">Contact Us module</a>.<br>- Consult with fellow developers and Apple engineers on the <a href="https://developer.apple.com/forums/">Apple Developer Forums</a>.<br>- Provide feedback on this message and your review experience by <a href="https://survey.apple.com/axm/survey/as/6a46ca0d464463cf1e8158e8">completing a short survey</a>.<br>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                <br/> <br/>

                                                <p style="color: #333333; margin:0; padding:0; line-height:1.6em; font-size:17px; font-family:system,-apple-system,-webkit-system-font,SFNSText,'Segoe UI','Helvetica Neue',Helvetica,Arial,sans-serif; -webkit-font-smoothing:antialiased;">
                                                    For details, next steps, and to ask questions about these issues, please visit the <a
                                                        href='https://appstoreconnect.apple.com/olympus/v1/session/switchTo/69a6de6f-9ffb-47e3-e053-5b8c7c11a4d1?targetUrl=/apps/6743322133/appstore/reviewsubmissions/details/bdc79e35-ec98-499e-93eb-288090ec4b52'
                                                        style="color: #0088cc; text-decoration: none;"
                                                        class="aapl-link">App Review
                                                    page</a> in App Store Connect.
                                                    <br/><br/>
                                                    Best regards,<br/>
                                                    App Review
                                                </p>
                                            </div>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>
                        <tr height="44" style="height:44px;">
                            <td></td>
                        </tr>
                    </table>

                    <div class="footer-wrapper" style="background-color:#fff;">
                        <table role="presentation" class="section" width="600" bgcolor="#ffffff"
                               style="background-color:#ffffff; border-collapse:collapse; border-spacing:0; margin:0 auto; padding:0; text-align:inherit; vertical-align:top; width:600px;">
                            <tr>
                                <td style="color:#999999; font-size:9px; line-height:12px; margin:0; mso-line-height-rule:exactly; padding:0; text-align:left; vertical-align:top;">

                                    <table role="presentation" class="footer"
                                           style="border-spacing:0; border-collapse:collapse; vertical-align:top; text-align:inherit; width:100%; margin:0px 0px 10px 0px; padding:0;">
                                        <tr style="vertical-align:top; text-align:left; padding:0;">
                                            <td style=" border-collapse:collapse !important; vertical-align:top; text-align:left; padding:25px 0 0 0;"
                                                valign="top">
                                                <p class="left-align-mobile"
                                                   style="color:#999999; font-size:10px; text-align:left; display:block; line-height:1.5em; margin:0; padding:0 10px 10px;"
                                                   align="center"> TM and ©
                                                    2026
                                                    Apple Inc.<br/>One Apple
                                                    Park Way, Cupertino, CA 95014.<br/><br/><a
                                                            href="https://www.apple.com/legal/internet-services/itunes/"
                                                            style="color:#999999; text-decoration:underline;">Terms
                                                        of Service</a> | <a href="https://www.apple.com/legal/privacy/"
                                                                            style="color:#999999; text-decoration:underline;">Privacy
                                                        Policy</a> | <a href="https://developer.apple.com/contact/"
                                                                        style="color:#999999; text-decoration:underline;">Contact
                                                        Us</a> | <a href="https://appstoreconnect.apple.com/"
                                                                    style="color:#999999; text-decoration:underline;">App Store
                                                        Connect</a></p>
                                            </td>
                                        </tr>
                                        <tr style="height:32px;">
                                            <td></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
        </table>

        </body>
        </html>
        """;
}
