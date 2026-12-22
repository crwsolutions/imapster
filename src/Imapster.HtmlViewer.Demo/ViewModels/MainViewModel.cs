using CommunityToolkit.Mvvm.ComponentModel;

namespace Imapster.HtmlViewer.Demo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _html =
        """
        <!--  -->
        <!--  -->
        <!-- /* Found in scripts if needed to be edited */ -->





        <!--  -->
        <!-- --><!-- -->

        <!--  -->

        <!DOCTYPE html>
        <html lang="en" xmlns="http://www.w3.org/1999/xhtml" xmlns:v="urn:schemas-microsoft-com:vml"     xmlns:o="urn:schemas-microsoft-com:office:office">

        <head>

            <meta name="robots" content="noindex, nofollow" />
            <meta name="referrer" content="no-referrer" />
            <meta name="color-scheme" content="light dark">
            <meta name="supported-color-schemes" content="light dark">
            <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" /><!-- utf-8 works for most cases -->
            <meta name="viewport" content="width=device-width"> <!-- Forcing initial-scale shouldn't be necessary -->
            <meta http-equiv="X-UA-Compatible" content="IE=edge"> <!-- Use the latest (edge) version of IE rendering engine -->
            <meta name="x-apple-disable-message-reformatting"> <!-- Disable auto-scale in iOS 10 Mail entirely -->
            <link rel="preconnect" href="https://fonts.googleapis.com">
            <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
            <title>Colin, Topdeals van de maand: wees er snel bij!</title> <!-- The title tag shows in email notifications -->

            <!-- Desktop Outlook fallbacks -->
            <!--[if mso]><style>font-weight: normal !important;} sup {font-size: 100% !important;} .outlookfix {display: block !important;} .button a {text-decoration: none !important;} .small-button a {width: 100% !important;} </style><![endif]-->

            <!-- 120 DPI Fix -->
            <!--[if gte mso 9]><xml><o:OfficeDocumentSettings><o:AllowPNG/><o:PixelsPerInch>96</o:PixelsPerInch></o:OfficeDocumentSettings></xml><![endif]-->

            <!-- Outlook Random Line Fix -->
            <!--[if mso]><style type="text/css">table {mso-line-height-rule: exactly;mso-margin-bottom-alt: 0;mso-margin-top-alt: 0;mso-table-lspace: 0pt; mso-table-rspace: 0pt;}</style><![endif]-->
            <style>
                <style>@supports(justify-content) {
                    .flex-nav {
                        width: 100% !important;
                        display: -webkit-box !important;
                        display: -moz-box !important;
                        display: -ms-flexbox !important;
                        display: -webkit-flex !important;
                        display: flex !important;
                        justify-content: space-between !important;
                    }
                }
            </style>
            <style>
                /* latin */
                @font-face {
                    font-family: 'Montserrat';
                    font-style: normal;
                    font-weight: 100 900;
                    font-display: swap;
                    mso-generic-font-family: swiss;
                    src: url(https://fonts.gstatic.com/s/montserrat/v26/JTUSjIg1_i6t8kCHKm459Wlhyw.woff2) format('woff2');
                    unicode-range: U+0000-00FF, U+0131, U+0152-0153, U+02BB-02BC, U+02C6, U+02DA, U+02DC, U+0304, U+0308, U+0329, U+2000-206F, U+2074, U+20AC, U+2122, U+2191, U+2193, U+2212, U+2215, U+FEFF, U+FFFD;
                }

                /* What it does: Prevent Samsung mail from changing color of texts that are just text but looks like link */
                #MessageViewBody a {
                    color: inherit;
                    text-decoration: none;
                    font-size: inherit;
                    font-family: inherit;
                    font-weight: inherit;
                    line-height: inherit;
                }

                /* What it does: Remove spaces around the email design added by some email clients. */
                /* Beware: It can remove the padding / margin and add a background color to the compose a reply window. */
                body,
                html {
                    margin: 0 auto !important;
                    padding: 0 !important;
                    height: 100% !important;
                    width: 100% !important;
                }

                /* What it does: Stops email clients resizing small text. */
                * {
                    -ms-text-size-adjust: 100%;
                    -webkit-text-size-adjust: 100%;
                }

                /* What it does: Centers email on Android 4.4 */
                div[style*="margin: 16px 0"] {
                    margin: 0 !important;
                }

                /* What it does: Fixes webkit padding issue. Fix for Yahoo mail table alignment bug. Applies table-layout to the first 2 tables then removes for anything nested deeper. */
                table {
                    border-spacing: 0 !important;
                    border-collapse: collapse !important;
                    table-layout: inherit !important;
                }

                table table table {
                    table-layout: auto;
                }

                /* Kitchen Sink control */
                a {
                    color: #000000;
                }

                /* What it does: Uses a better rendering method when resizing images in IE. */
                img {
                    -ms-interpolation-mode: bicubic;
                    border: 0 !important;
                    outline: none;
                }

                /* What it does: Iphone Gmail Link blue color preventation */
                u+#body a {
                    color: inherit;
                    text-decoration: none;
                    font-size: inherit;
                    font-family: inherit;
                    font-weight: inherit;
                    line-height: inherit;
                }

                /* What it does: A work-around for email clients meddling in triggered links. */
                *[x-apple-data-detectors],
                /* iOS */
                .x-gmail-data-detectors,
                /* Gmail */
                .aBn,
                .x-gmail-data-detectors * {
                    border-bottom: 0 !important;
                    cursor: default !important;
                    color: inherit !important;
                    text-decoration: none !important;
                    font-size: inherit !important;
                    font-family: inherit !important;
                    font-weight: inherit !important;
                    line-height: inherit !important;
                }

                /* What it does: Prevents Gmail from displaying an download button on large, non-linked images. */
                .a6S {
                    display: none !important;
                    opacity: 0.01 !important;
                }

                /* If the above doesn't work, add a .g-img class to any image in question. */
                img.g-img+div {
                    display: none !important;
                }

                sup {
                    line-height: 10px;
                    font-size: 70%;
                    vertical-align: top;
                    mso-text-raise: 20%;
                }

                .desktop-hide {
                    display: none !important;
                }

                dl,
                ol,
                ul {
                    display: inline-table;
                    list-style-position: inside;
                }
            </style>
            <style>
                /* Mobile Specific CSS */
                @media only screen and (max-width: 480px) {
                    .image.padding {
                        padding: 30px !important;
                    }

                    .background {
                        background: transparent !important;
                    }

                    .center {
                        text-align: -webkit-center !important;
                        text-align: center !important;
                    }

                    #resize,
                    .image img,
                    .resize,
                    .wrapper {
                        min-width: 0 !important;
                        width: 100% !important;
                        height: auto !important;
                        border: 0 !important;
                        border-radius: 0 !important;
                    }

                    .column {
                        display: block !important;
                        width: 100% !important;
                        height: auto !important;
                        border-left: 0 !important;
                        border-right: 0 !important;
                        text-align: left !important;
                    }

                    .column-3 {
                        display: inline-block !important;
                        width: 32% !important;
                        height: auto !important;
                        border-left: 0 !important;
                        border-right: 0 !important;
                    }

                    .column-2 {
                        display: inline-block !important;
                        width: 49% !important;
                        height: auto !important;
                        border-left: 0 !important;
                        border-right: 0 !important;
                    }

                    .imagealtextfix {
                        width: 49% !important;
                        height: auto !important;
                        border-left: 0 !important;
                        border-right: 0 !important;
                        vertical-align: inherit !important;
                    }

                    .content-wrapper-small {
                        width: 88% !important;
                        margin: 0 auto;
                    }

                    .content-wrapper {
                        width: 100% !important;
                    }

                    .stylingblock-content-wrapper {
                        width: 100% !important;
                    }

                    .half-width {
                        width: 43% !important;
                    }

                    .mobile-width-fix {
                        width: 200px !important;
                    }

                    .full-width {
                        width: 100% !important;
                        min-width: 280px !important;
                    }

                    .full-width-img {
                        width: 100% !important;
                    }

                    .height-auto {
                        height: auto !important;
                    }

                    .desktop-hide {
                        display: table !important;
                    }

                    .mobile-hide {
                        display: none !important;
                    }

                    .canvas-padding-mobile {
                        padding: 0 25px !important;
                    }

                    .canvas-padding-mobile-50 {
                        padding: 0 25px 0px 50px !important;
                    }

                    .canvas-padding-mobile-15 {
                        padding: 0 15px !important;
                    }

                    .canvas-padding-mobile-10 {
                        padding: 0 10px !important;
                    }

                    .canvas-padding-mobile-5 {
                        padding: 0 5px !important;
                    }

                    .mobile-padding-top-30 {
                        padding: 30px 0 0 0 !important;
                    }

                    .mobile-padding-top-15 {
                        padding: 15px 0 0 0 !important;
                    }

                    .canvas-padding-0 {
                        padding: 0 0 !important;
                    }

                    .herocontent_td {
                        width: 30px !important;
                    }

                    .mobile-bg {
                        background-size: contain !important;
                    }

                    .small-button {
                        width: 97% !important;
                    }

                    .small-img {
                        width: 97.5% !important;
                        height: auto !important;
                    }

                    .imagetable-border-fix {
                        border-bottom: 1px solid;
                    }
                }

                /* iPhone 5, SE, small Android devices */
                @media only screen and (max-width: 360px) {
                    .canvas-padding-mobile {
                        padding: 0 20px !important;
                    }

                    .canvas-padding-mobile-50 {
                        padding: 0 20px 0 40px !important;
                    }

                    .timer-padding {
                        padding: 0 12px !important;
                    }
                }
            </style>
            <style>
                @media only screen and (max-width: 480px) {
                    .imagetable_sideborder_mob {
                        border-left: 0 !important;
                        border-right: 0 !important;
                    }

                    .left_padding_0_m {
                        padding-left: 0 !important;
                    }

                    .left_padding_5_m {
                        padding-left: 5px !important;
                    }

                    .left_padding_10_m {
                        padding-left: 10px !important;
                    }

                    .left_padding_20_m {
                        padding-left: 20px !important;
                    }

                    .left_padding_50_m {
                        padding-left: 50px !important;
                    }

                    .right_padding_0_m {
                        padding-right: 0 !important;
                    }

                    .right_padding_5_m {
                        padding-right: 5px !important;
                    }

                    .right_padding_10_m {
                        padding-right: 10px !important;
                    }

                    .right_padding_20_m {
                        padding-right: 20px !important;
                    }

                    .right_padding_25_m {
                        padding-right: 25px !important;
                    }

                    .right_padding_50_m {
                        padding-right: 50px !important;
                    }

                    .top_padding_5_m {
                        padding-top: 5px;
                    }

                    .top_padding_10_m {
                        padding-top: 10px !important;
                    }

                    .top_padding_20_m {
                        padding-top: 20px !important;
                    }

                    .bottom_padding_5_m {
                        padding-bottom: 5px !important;
                    }

                    .bottom_padding_10_m {
                        padding-bottom: 10px !important;
                    }

                    .bottom_padding_20_m {
                        padding-bottom: 20px !important;
                    }

                    .font_h1 {
                        font-size: 28px !important;
                        line-height: 28px !important;
                    }

                    .font_h2 {
                        font-size: 24px !important;
                        line-height: 24px !important;
                    }

                    .font_h3 {
                        font-size: 20px !important;
                        line-height: 20px !important;
                    }

                    .font_h4 {
                        font-size: 18px !important;
                        line-height: 18px !important;
                    }

                    .font_h5 {
                        font-size: 16px !important;
                        line-height: 16px !important;
                    }

                    .font_h6 {
                        font-size: 16px !important;
                        line-height: 16px !important;
                    }

                    .font_subtitle {
                        font-size: 14px !important;
                        line-height: 14px !important;
                    }

                    .font_default {
                        font-size: 14px !important;
                        line-height: 16px !important;
                    }

                    .font_navigation {
                        font-size: 12px !important;
                        line-height: 15px !important;
                    }

                    .logo_mobile {
                        width: 126px !important
                    }

                    .profile_mobile {
                        width: 47px !important
                    }

                    .img_m1_211_slope {
                        width: 213px !important;
                    }

                    .img_m1_221_slope {
                        width: 237px !important;
                    }

                    .img_m1_231_slope {
                        width: 291px !important;
                    }

                    .img_m4 {
                        width: 207px !important;
                    }
                }

                /* iPhone 5, SE, small Android devices */
                @media only screen and (max-width: 360px) {
                    .img_m4 {
                        width: 157px !important;
                    }
                }
            </style>
            <style>
                /* DARKMODE FIXES NON MSO */
                @media (prefers-color-scheme: dark) {

                    /*  -->*/
                    .darkmode-bgcolor {
                        background-color: #4b4f54 !important;
                    }

                    .explore-nav-link {
                        border-bottom: 3px solid #fff !important;
                    }

                    a {
                        color: #ffffff !important;
                    }

                    hr {
                        color:  !important;
                    }

                    .darkmode_border {
                        border: 1px solid #FFFFFF;
                    }

                    .dark-img {
                        display: block !important;
                        overflow: visible !important;
                        float: none !important;
                        line-height: auto !important;
                        margin-top: 0 !important;
                        visibility: inherit !important;
                    }

                    .light-img {
                        display: none !important;
                    }

                    #logo-table td,
                    table#content,
                    td#content {
                        background-color: #000000 !important;
                    }
                }
            </style>
            <!--[if !mso]><!-->
            <style>
                u+.body *[data-ogsc] .light-img {
                    display: none !important;
                }

                u+.body *[data-ogsc] .dark-img {
                    display: block !important;
                }

                u+.body img.dark-img {
                    display: block !important;
                }

                u+.body img.light-img {
                    display: none !important;
                }
            </style>
            <!--<![endif]-->
            <style>
                .x_dark-img {
                    display: none !important;
                }

                .x_light-img {
                    display: block !important;
                }

                [data-ogsc] .dark-img {
                    display: block !important;
                }

                [data-ogsc] .light-img {
                    display: none !important;
                }

                [data-ogsb]>*,
                [data-ogsc] * {
                    border-color: #f2f2f2 !important;
                }

                /*  -->*/
            </style>
            <!-- 
        /* Start Dark Mode Styling */ -->
        <style>
          /* Apply dark mode styles when the user's system prefers dark mode */
          @media (prefers-color-scheme: dark) {
            /* Background color for table elements */
            table#content-000000 {
              background-color: #000000 !important;
            }
            table#content-ffffff {
              background-color: #ffffff !important;
            }
            table#content-4b4f54 {
              background-color: #4b4f54 !important;
            }
            table#content-eceded {
              background-color: #eceded !important;
            }
            table#content-343a40 {
              background-color:#343a40 !important;
            }


            /* Text color for content elements */
            .content-000000 {
              color: #000000 !important;
            }
            /* Text color for content elements */
            .content-ffffff {
            color: #ffffff !important;
            }
          }

        </style>
        <!-- /* End Dark Mode Styling */ -->
        </head>

        <body class="darkmode-bgcolor" id="body" width="100%" bgcolor="#eceded"     style="margin: 0; mso-line-height-rule: exactly;"><style type="text/css">
        div.preheader 
        { display: none !important; } 
        </style>
        <div class="preheader" style="font-size: 1px; display: none !important;">Bespaar groots op geselecteerde camera’s, lenzen en printers</div>
            <center class="darkmode-bgcolor" style="width: 100%; background: #eceded;">


                <!-- START PREHEADER FIX EMPTY SPACE -->
                <!--[if !mso]><!-->
                <table role="presentation" class="preheader" style="display:none;" cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td>

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                            &#847; &zwnj; &nbsp; &#8199;

                        </td>
                    </tr>
                </table>
                <!--<![endif]-->
                <!-- END PREHEADER FIX EMPTY SPACE -->

                <div style="max-width: 600px; margin: auto;" width="100%">
                    <!-- Email Body : BEGIN -->
                    <table role="presentation" id="content" class="content-wrapper" cellspacing="0" cellpadding="0" border="0"                 align="center" width="600" style="width: 600px; background-color: #ffffff">
                        <tr>
                            <td>
                                <!-- HEADER: BEGIN -->
                                <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner"><!--  --><!-- HEADER PREHEADER AND VIEWONLINE: BEGIN -->
        <table align="center" border="0" cellpadding="0" cellspacing="0" id="content-000000" role="presentation" style="background-color: #ffffff;" width="100%">

            <tr>
                <td style="padding-top: 15px; font-size: 1px; line-height: 1px;">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="center" class="canvas-padding-mobile" style="padding: 0px 50px">
                    <table align="center" border="0" cellpadding="0" cellspacing="0" role="presentation" style="max-width:500px" width="100%">

                        <tr>
                            <td class="column content-000000 content-ffffff" style="padding-right: 10px; text-align:left; color: #4b4f54; font-size: 12px; line-height: 12px; font-weight: 500; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif;">
                                Bespaar groots op geselecteerde camera’s, lenzen en printers</td>
                            <td class="column" style="padding-top: 5px; font-size: 1px; line-height: 1px;">
                                &nbsp;</td>
                            <td class="column content-ffffff" style="text-align: right; color: #4b4f54; font-size: 12px; line-height: 12px; font-weight: 500; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif;">
                                <!--  --><a  class="content-ffffff" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJArBgQo9qJ871d4iNNefLFRPs5XyW-zq7zjZNLMTZMzUuFg9E6EUnG1pwPZbaH6iNT0SBqMsEVovvxWai78thiP7mmgFg572KU" style="text-transform: uppercase; color: #4b4f54; font-size: 12px; line-height: 12px; font-weight: 500; text-decoration: underline; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif;">Bekijken in een browser</a>
                                <!--  -->
                            </td>
                        </tr>
                    </table>
                </td>
            </tr><!--  -->
            <tr>
                <td style="padding-top: 15px; font-size: 1px; line-height: 1px;">
                    &nbsp;</td>
            </tr><!-- -->
        </table>
        <!-- HEADER PREHEADER AND VIEWONLINE: END --><!-- HEADER TOPBAR : BEGIN --><!--  -->
        <table align="center" border="0" cellpadding="0" cellspacing="0" id="content-000000" role="presentation" style="background-color: #ffffff;" width="100%">

            <tr>
                <td align="center" class="canvas-padding-mobile" style="height: 2px; padding:0 50px;">
                    <img src="https://image.s7.sfmc-content.com/lib/fe8c1373776d04787c/m/1/line2.png" style="display: block; height: 2px; width: 100%;">
                </td>
            </tr>
        </table>
        <table align="center" border="0" cellpadding="0" cellspacing="0" id="content-000000" role="presentation" style="background-color: #ffffff; width: 100%; max-width:600px;" width="100%">
            <tr>
                <td style="padding-top: 15px; font-size: 1px; line-height: 1px;">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="left" class="canvas-padding-mobile" style="padding: 0px 50px">
                    <table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">
                        <tr>
                            <td align="center" class="column content-ffffff font_navigation" style="text-decoration: none; text-transform: uppercase; font-size: 14px; line-height: 18px; font-weight: 600; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; color: #000000;" valign="top" width="100%">
                                <!-- WRAPPED NAV ITEMS --->
                                <center>
                                    <!----><a  data-linkto="other" class="font_navigation" style="text-decoration: none; text-transform: uppercase; font-size: 14px; line-height: 18px; font-weight: 600; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; color: #000000;" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJAuOxfO7vzuEMiPFeS9Y6MnOAc5EVvfPA2fQ3E4k_PMV2Y_y5nLDVUUuTQXmfMYnUKZDPEo3mseTtKCeKKSWVGI4AAIFzFWr3yGvqRS" target="_blank">Camera's</a> <!--  -->
                                    <!----> <span>
                                        &nbsp; &bull; &nbsp; </span> <a  class="font_navigation" data-linkto="other" style="text-decoration: none; text-transform: uppercase; font-size: 14px; line-height: 18px; font-weight: 600; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; color: #000000;" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJAw9v1XCv27P7vuCBhOTSWu9fbglyBTND6VVRmXHQViA8nobHK_8ts6rVso4_tUv-glH4tkKdaSiCZMPSOfO90g-vHTe4o97VnLjX38" target="_blank"> Objectieven</a> <!--  -->
                                    <!----> <span>
                                        &nbsp; &bull; &nbsp; </span> <a  data-linkto="other" class="font_navigation" style="text-decoration: none; text-transform: uppercase; font-size: 14px; line-height: 18px; font-weight: 600; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; color: #000000;" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJAyoSRsTELRnTY08G7Z5pSH1ROFv186J3GR4uGX0V_PwZEd1S-FqHsrUli4L5sNEQCRl-gm4dzD8mGwLvN_H87jyGarscYEaKNQ6ncO" target="_blank"> Printers</a> <!--   -->
                                    <!----> <span>
                                        &nbsp; &bull; &nbsp; </span> <a  data-linkto="other" class="font_navigation" style="text-decoration: none; text-transform: uppercase; font-size: 14px; line-height: 18px; font-weight: 600; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; color: #000000;" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJA0IgbSUgHdmMTmmS5Ek3UrrN0Dp62ei88tghOyIsMovWytg4zgkXdRbycpCS5ShrfwcuSUzEVYrb8nydvHCV3I4ky1vxPPnwBQfGKq" target="_blank"> Inkt</a> <!--   -->
                                    <!----> <span> <!--[if mso]><br><![endif]-->
                                        &nbsp; &bull; &nbsp; </span> <a  data-linkto="other" class="font_navigation" style="text-decoration: none; text-transform: uppercase; font-size: 14px; line-height: 18px; font-weight: 600; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; color: #000000;" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJA1ifH_rIm8JsLpT5cSRbYsszYWa8zoCF_vIGhX-vmdfayl1fF45qRe41Cca1nxhvLDo316-5P4av18BEIYD1IMy1Wcn7tQPaFGn1Qm" target="_blank"> Officiële webshop</a> <!--   -->
                                    <!-- -->
                                    <!-- -->
                                    <!-- -->
                                    <!-- --> <!-- -->
                                </center>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <!-- --><!-- HEADER TOPBAR : END  --><!-- HEADER LOGO AND PROFILE : BEGIN  --><!--  -->
        <table align="center" border="0" cellpadding="0" cellspacing="0" id="content-000000" role="presentation" style="background-color: #ffffff" width="100%">
            <!--  -->
            <tr>
                <td style="height: 15px; font-size: 0px;">
                    <img class="light-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/f7bba6b7-e7d3-413f-a537-992cbccba2e7.png" style="display: block; width: 100%; height: 15px;">
                    <!--[if !mso]><!--> <img class="dark-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/5288f775-6399-430d-b922-b95ca1ce3489.png" style="display: none; width: 100%; height: 15px;"> <!--<![endif]-->
                </td>
            </tr><!--  -->
            <tr>
                <td align="left">
                    <table align="left" border="0" cellpadding="0" cellspacing="0" class="resize" role="presentation" style="width:100%;">
                        <tr>
                            <td align="left">
                                <table align="left" border="0" cellpadding="0" cellspacing="0" role="presentation" style="width:100%">
                                    <tr>
                                        <td align="left">
                                            <a  data-linkto="other" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJA2UknvwmzE5DNbuhZKGFZLffsF9v7vcZW6Rs4Q9cRYHcF03vuUXV4u_jL4XQCqIr4HkjlLlQKaLDxemyUVWAxHmu5w7xdggFL4RpfM" target="_blank"><img alt="Canon Logo" class="logo_mobile" data-assetid="332933" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/57a7f4b8-7b91-4d77-8f6b-b5f9be8703e2.png" style="width: 234px; max-width: 234px; height: auto; margin: 0px 0px; display: block; padding: 0px;" width="234"></a>
                                        </td>
                                        <!--  --><!-- --><!--  -->
                                        <td align="right" class="content-ffffff canvas-padding-mobile" style="font-size: 12px; line-height: 15px; font-weight: 400; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; color: #000000; padding: 0 50px 0 0;">
                                            <span style="font-weight: bold; text-transform: uppercase;">CANON CLUB</span><br>
                                            Puntensaldo: 125.00<br>
                                            Lidmaatschapsnummer. 151348728
                                        </td><!-- --><!-- -->
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table><!-- --><!-- HEADER LOGO AND PROFILE : END --></td></tr></table>
                                <!-- HEADER: END -->
                                <!-- EDITABLE AREA : BEGIN -->
                                <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner"><!--  --><!-- --><!-- BASIC CONTENT : BEGIN --><!-- CONTENT START: M1 --><table align="center" border="0" cellpadding="0" cellspacing="0" id="content-000000" role="presentation" style="background-color: #ffffff" width="100%">

        		<tr>
        			<td align="left">
        				<table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">

        						<tr>
        							<td align="right" class="column" valign="top" width="600">
        								<table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">
        									<!--  -->
        										<tr>
        											<td align="left" style="font-size: 0px;">
        												<a  data-linkto="other" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJA6F6nRfdO6Pv2mL0IeRht4R_u5haD0gMmmyk_XnjsXC3LVTMjG15ekXnWZ1C5ysz-w5PSqVlLAuVm7yjBZqSxzs4LH7Gajm8gWcry9" target="_blank"><!--[if mso]> <img alt="" class="full-width-img" data-assetid="333414" height="auto" src="https://cdn.media.amplience.net/i/canon/ecom_Benamic_Cashback_Sept26_600x200_an" style="height: auto; display: inline-block; padding: 0px; width: 600 !important;" width="600"> <![endif]--> <!--[if !mso]><!--> <img alt="" class="full-width-img" data-assetid="333414" height="auto" src="https://cdn.media.amplience.net/i/canon/ecom_Benamic_Cashback_Sept26_600x200_an" style="height: auto; display: inline-block; padding: 0px; width: 100% !important;" width="100%"><!--<![endif]--> </a></td></tr><tr>
        											<td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
        												&nbsp;</td></tr><!--  --><tr>
        											<!--[if mso]> <td align="left" class="canvas-padding-mobile  content-ffffff font_h1" style="padding: 0 50px; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 40px; line-height: 50px; font-weight: 700; text-transform: uppercase; color: #000000;"> CLAIM TOT € 300,- CASHBACK</td> <![endif]--><!--[if !mso]><!--><td align="left" class="canvas-padding-mobile  content-ffffff font_h1" style="padding: 0 50px; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 40px; line-height: 40px; font-weight: 700; text-transform: uppercase; color: #000000;">
        												CLAIM TOT € 300,- CASHBACK</td><!--<![endif]--></tr><tr>
        											<td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
        												&nbsp;</td></tr></table></td></tr></table></td></tr></table><table align="center" border="0" cellpadding="0" cellspacing="0" id="content-000000" style="max-width:600px;background-color: #ffffff" width="100%">

        		<tr>
        			<td align="center" style="line-height:1px;">
        				<table border="0" cellpadding="0" cellspacing="0" height="auto" width="100%">
        					<!--[if mso]> <tr> <td colspan="5" style="height:3px;line-height:3px;font-size:1px;" height="3"> &nbsp;</td></tr> <![endif]--><!--[if !mso]><!--->
        						<tr>
        							<td colspan="5" style="line-height:0px;font-size:0px;padding-top:0.5%">
        								&nbsp;</td></tr><!--<![endif]--><tr>
        							<td align="left" style="width:33.33333%" width="33.33333%">
        								<a href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJA9kR5rM6eQOXhhAap58hPCl7rCc-6eLzFQ_7aD-sSylTzOqVvBTuZi4BQ3vqfUi5kMK5C_uTya56NWCKZrbRwzHdPaLcfmNIbSdW5t" style="dislay:block;" target="_blank"><img alt="Collage van een Canon-lens, -printer en -camera" border="0" class="full-width-img" data-assetid="338542" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/23e8865f-5480-4262-8c82-54befd8f24c1.png" style="display:block;width:100%" width="200"></a></td><td align="center" style="width:33.33333%" width="33.33333%">
        								<a href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJA-QcRxudmrlPmALDhE_NSr7a4VqNGkkgwiNK8FddASnJyAL4KPP8HTsRAbZAgLgVj1qdOjYeO3Fbd5LDuyWPOXiaR1cV2ZF_9vt5Ib" style="dislay:block;" target="_blank"><img alt="Collage van een Canon-lens, -printer en -camera" border="0" class="full-width-img" data-assetid="338542" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/837501dd-bab7-47b0-8579-a0f8a6e1639e.png" style="display:block;width:100%" width="200"></a></td><td align="right" style="width:33.33333%" width="33.33333%">
        								<a href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJA_GJRg6ycJrzXFz4NUGzzjcpWSR_5eScOTzoH4OWGwnQkIpgyVD_Vv4Ws3_2mug2fpN6FgKSEgfmpaPaF0VoXfVAG8RaDOsxvfGSzU" style="dislay:block;" target="_blank"><img alt="Collage van een Canon-lens, -printer en -camera" border="0" class="full-width-img" data-assetid="338542" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/f16fdb79-95bb-4930-9ba5-39ad643ef77a.png" style="display:block;width:100%;" width="200"></a></td></tr><!--[if mso]> <tr> <td colspan="5" style="height:3px;line-height:3px;font-size:1px;" height="3"> &nbsp;</td></tr> <![endif]--><!--[if !mso]><!---><tr>
        							<td colspan="5" style="line-height:0px;font-size:0px;padding-top:0.5%">
        								&nbsp;</td></tr><!-- <![endif]--></table><!-- DUAL TABLE LAYOUT - IMAGE LEFT / TEXT RIGHT : END --></td></tr><tr>
        			<td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
        				&nbsp;</td></tr></table><table align="center" border="0" cellpadding="0" cellspacing="0" id="content-000000" role="presentation" style="background-color: #ffffff" width="100%">

        		<tr>
        			<td align="left">
        				<table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">

        						<tr>
        							<td align="right" class="column" valign="top" width="600">
        								<table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">
        									<!--  -->
        										<tr>
        											<!--[if mso]> <td align="left" class="canvas-padding-mobile  content-ffffff font_h2" style="padding: 0 50px; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 32px; line-height: 40px; font-weight: 700; text-transform: uppercase; color: #000000;"> SHOP. BESPAAR. CREËER.</td> <![endif]--><!--[if !mso]><!--><td align="left" class="canvas-padding-mobile  content-ffffff font_h2" style="padding: 0 50px; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 32px; line-height: 32px; font-weight: 700; text-transform: uppercase; color: #000000;">
        												SHOP. BESPAAR. CREËER.</td><!--<![endif]--></tr><tr>
        											<td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
        												&nbsp;</td></tr><!--  --><tr>
        											<td align="left" class="canvas-padding-mobile content-ffffff font_default" style="padding: 0 50px; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 14px; line-height: 18px; font-weight: 400; color: #000000;">
        												Krijg dubbele cashback tot € 300,- op geselecteerde Canon-systeemcamera's en -lenzen. Volg onderstaande stappen om te besparen</td></tr><tr>
        											<td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
        												&nbsp;</td></tr><!--  --><tr>
        											<td align="left" class="canvas-padding-mobile" style="padding: 0 50px;">
        												<div>
          <!--[if mso]>

            <v:roundrect xmlns:v="urn:schemas-microsoft-com:vml" xmlns:w="urn:schemas-microsoft-com:office:word" alt="Bestel nu" href="https://www.canon.nl/store/camp/double-cashback/" style="height:40px;
            v-text-anchor:middle;
            mso-wrap-style: none; 
            mso-fit-shape-to-text: true;"
            arcsize="100%" 
            strokecolor="#cc0000" 
            fillcolor="#cc0000">
            <w:anchorlock/>
            <center style="
            margin: 0px 16px 0px 16px; 
            mso-line-height-rule:exactly; 
            text-transform: uppercase;
            color: #ffffff;
            font-family:'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; 
            font-size: 16px; line-height: 19px; font-weight: 500;
            "
            >Bestel nu

            </center>
            </v:roundrect>
            <![endif]-->

          <a 
              href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBAqji0qWTbA5WUwpvP2WfJy4XswR1Z31UVM0mPB96hBIRd4G5_2T5tlDa2gP5sw-t_teYlHStb4wQr4D3mIgEOwDaIJnEBRpOtzj0N" id=""
              style="
              font-size: 16px; line-height: 1; font-weight: 500;
              padding: 10px 32px; 
              background-color: #cc0000; 
              color: #ffffff !important; 
              border:1px solid #cc0000; 
              border-radius:25px; 
              display:inline-block;
              font-family:'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; 
              text-align:center; 
              text-transform: uppercase; 
              text-decoration:none;
              -webkit-text-size-adjust:none; 
              mso-hide:all;">
              Bestel nu</a>
        </div></td></tr><tr>
        											<td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
        												&nbsp;</td></tr><!--  --></table></td></tr></table></td></tr></table><!-- BASIC CONTENT : END --><!-- CONTENT END: M1 --></td></tr></table><table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner"><!-- --><!-- --><!-- CONTENT M2 START --><table align="center" border="0" cellpadding="0" cellspacing="0" id="content-000000" role="presentation" style="background-color: #ffffff" width="100%">

          <tr>
           <td align="left">
            <table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">

              <tr>
               <td align="right" class="column" valign="top" width="600">
                <table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">
                 <!--  --><!--  --><tr>
                   <td align="left" style="font-size: 0px;">
                    <a  data-linkto="other" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBBH7D9Q8UuaHZlq87Gj03BOAyex_-m3lpMQebOwoG1SKYVF0ekuu4npyswaoboEAROCrL3t_oW6nFCS2oNW50LSjxMmtCjzbccZ84m" target="_blank"><!--[if mso]>                                               <img alt=""                                                   class="full-width-img" data-assetid="333441" height="auto"                                                   src="https://cdn.media.amplience.net/i/canon/ecom_Free_Delivery_Jul26_446x298_an"                                                   style="height: auto; display: inline-block; padding: 0px; width: 446 !important;"                                                   width="446">                                                   <![endif]--> <!--[if !mso]><!--> 
        <img alt="" class="full-width-img" data-assetid="333441" height="auto" src="https://cdn.media.amplience.net/i/canon/ecom_Free_Delivery_Jul26_446x298_an" style="height: auto; display: inline-block; padding: 0px; width: 75% !important;" width="75%"></a> <!--<![endif]--></td></tr><!--  --><tr>
                   <td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
                    &nbsp;</td></tr><!--  --><!--  --><!--  --><tr>
                   <!--[if mso]>                                       <td align="left"                                           class="left_padding_50_m right_padding_20_m  content-ffffff font_h2"                                           style="padding: 0 50px 0 150px; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 32px; line-height: 40px; font-weight: 700; text-transform: uppercase; color: #000000;">                                           Gratis standaardlevering</td>                                       <![endif]--><!--[if !mso]><!--><td align="left" class="left_padding_50_m right_padding_20_m  content-ffffff font_h2" style="padding: 0 50px 0 150px; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 32px; line-height: 32px; font-weight: 700; text-transform: uppercase; color: #000000;">
                    Gratis standaardlevering</td><!--<![endif]--></tr><tr>
                   <td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
                    &nbsp;</td></tr><!--  --><tr>
                   <td align="left" class="left_padding_50_m right_padding_20_m content-ffffff font_default" style="padding: 0 50px 0 150px; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 14px; line-height: 18px; font-weight: 400; color: #000000;">
                    Gratis bij bestellingen vanaf € 30,00<br> € 1,99 voor bestellingen tot € 30,00</td></tr><tr>
                   <td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
                    &nbsp;</td></tr><!--  --><tr>
                   <td align="left" class="left_padding_50_m right_padding_20_m" style="padding: 0 50px 0 150px;">
                    <div>
          <!--[if mso]>

            <v:roundrect xmlns:v="urn:schemas-microsoft-com:vml" xmlns:w="urn:schemas-microsoft-com:office:word" alt="Bestel nu" href="https://www.canon.nl/store/" style="height:40px;
            v-text-anchor:middle;
            mso-wrap-style: none; 
            mso-fit-shape-to-text: true;"
            arcsize="100%" 
            strokecolor="#cc0000" 
            fillcolor="#cc0000">
            <w:anchorlock/>
            <center style="
            margin: 0px 16px 0px 16px; 
            mso-line-height-rule:exactly; 
            text-transform: uppercase;
            color: #ffffff;
            font-family:'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; 
            font-size: 16px; line-height: 19px; font-weight: 500;
            "
            >Bestel nu

            </center>
            </v:roundrect>
            <![endif]-->

          <a 
              href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBCMglLDNWJbQcrBbGJhbwNejdlQ0DZgEN28kyzNDkwhUuQdSQW538ZTThv1gQrbhRZHc-aMyWMkVIvqaMPMgTqxoWhhGAZkl7aYIHS" id=""
              style="
              font-size: 16px; line-height: 1; font-weight: 500;
              padding: 10px 32px; 
              background-color: #cc0000; 
              color: #ffffff !important; 
              border:1px solid #cc0000; 
              border-radius:25px; 
              display:inline-block;
              font-family:'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; 
              text-align:center; 
              text-transform: uppercase; 
              text-decoration:none;
              -webkit-text-size-adjust:none; 
              mso-hide:all;">
              Bestel nu</a>
        </div></td></tr><tr>
                   <td style="padding-top: 30px; font-size: 0px; line-height: 0px;">
                    &nbsp;</td></tr><!--  --></table></td></tr></table></td></tr></table><!-- CONTENT M2 END --></td></tr></table>
                                <!-- EDITABLE AREA : END -->
                                <!-- FOOTER: BEGIN -->
                                <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner"><!--  -->
        <!-- Footer: BEGIN -->
        <!-- Footer SOCIALS TOP : BEGIN -->

        <table align="left" border="0" cellpadding="0" cellspacing="0" id="content-000000" role="presentation" style="width:100%; max-width:600px; background-color: #000000" width="100%">
            <tr>
                <td style="padding-top: 15px; font-size: 1px; line-height: 1px;">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="left" class="canvas-padding-mobile" style="padding: 0px 50px">
                    <table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">
                        <tr>
                            <!-- BLOCK LEFT -->
                            <td align="right" class="column" valign="top" width="40%">
                                <table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">
                                    <tr>
                                        <td align="left">
                                            <a  data-linkto="other" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBDhgELQ7F2Y1lcabmqtdS-3s7aYXfLasjagHqFlMPcCUVc2OCLP1K97iZzEg326KF1JP7vFm-Stm6EivZHU2sILFxTt0VTW-8j5LJh" target="_blank">
                                                <img alt="Canon" class="light-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/01aac05e-a5b6-4572-b758-b444cc9bf7eb.png" data-assetid="332981" style="width: 120px; max-width: 120px; height: auto; margin: 0px 0px; display: block; padding: 0px;" width="120">
                                                <!--[if !mso]><!-->
                                                <img alt="Canon" class="dark-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/92913579-b846-4e8c-8c0a-09136dbca110.png" data-assetid="334399" style="width: 120px; max-width: 120px; margin:0 0;height: auto; display: none; padding: 0px;" width="120"> <!--<![endif]-->
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <!-- END BLOCK LEFT -->
                            <td class="column" style="padding-top: 5px; font-size: 1px; line-height: 1px;">
                                &nbsp;
                            </td><!--  -->
                            <!-- BLOCK RIGHT -->
                            <td align="right" class="column" valign="top" width="60%">
                                <table align="right" border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">
                                    <tr class="flex-nav">
                                        <!--  -->
                                        <td align="left" style="font-size:1px;">
                                            <a  href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBEs3RJdNZMwdNun5A8VXqr9Xx7woQMKo7siCXN2pI7KF7WXyLm-XyMwQTNK-UE42rYhInkbYu1KWJRFBG3KTl82k4KZABe6q2Ipxsk" target="_blank">
                                                <img alt="Instagram" border="0" class="light-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/41f3cea8-e2e8-4f10-a55d-9a041c485a81.png" style="display:inline-block; border-style:none; height:auto; width: 32px;" width="32">
                                                <!--[if !mso]><!-->
                                                <img alt="Instagram" class="dark-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/e074fb3f-6554-49b1-84d0-9aadc7c950ae.png" style="display:none" width="32">
                                                <!--<![endif]-->
                                            </a>
                                        </td><!-- -->
                                        <!--  -->
                                        <td align="left" style="font-size:1px;">
                                            <a  href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBFL0QLGR11YO_Yg4FtJPbv2n1G_xi3dvmDxBxIi7cmEVSwltJrPWe52mZBUSLXOCIXiz53PeOXZIhta7imkWG70H3Y03Jl-efk5ogp" target="_blank"><img alt="YouTube" border="0" class="light-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/946b56a1-6c2e-4a62-bcd9-f3eeda7223ef.png" style="display:inline-block; border-style:none; height:auto; width: 32px;" width="32"> <!--[if !mso]><!--><img alt="YouTube" class="dark-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/bba8cb4e-5ae8-4bb3-bb3e-9d07064e1bd8.png" style="display:none" width="32"> <!--<![endif]--> </a>
                                        </td><!-- -->
                                        <!--  -->
                                        <td align="left" style="font-size:1px;">
                                            <a  href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBGmQj3MdPi6WtAJT5Ugog3w857OxugILEg4YgEeq17bVPiiEp7OfNaQ27J3Q84D_NTBl89yAXn-tMIwJZ4xxMTyZ0Y4kpq09zMr-vP" target="_blank"><img alt="TikTok" border="0" class="light-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/a918d928-0956-4da2-89ee-fcf51bcab9d5.png" style="display:inline-block; border-style:none; height:auto; width: 32px;" width="32"> <!--[if !mso]><!--><img alt="TikTok" class="dark-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/9f09e847-a5f2-47f5-9b8e-051e4c4eaa91.png" style="display:none" width="32"> <!--<![endif]--> </a>
                                        </td><!-- -->
                                        <!--  -->
                                        <td align="left" style="font-size:1px;">
                                            <a  href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBHztvWa_61FFhttfhxFShXW1of-I09ekDRJILCEb-yt3vmPVgeXPg0KKMRmyL6gjP-PJn6mHWYhMOiYXA3RUanTa8lMrfE3l_YHMhM" target="_blank"><img alt="Canon Facebook" border="0" class="light-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/8ce57aab-3f27-463c-ac76-d50bec21cbd8.png" style="display:inline-block; border-style:none; height:auto; width: 32px;" width="32"> <!--[if !mso]><!--><img alt="Canon Facebook" class="dark-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/b2d309dd-016c-4f9c-9e87-e9fdba1d2a2d.png" style="display:none" width="32"> <!--<![endif]--> </a>
                                        </td><!-- -->
                                        <!-- -->
                                        <!--  -->
                                        <td align="left" style="font-size:1px;">
                                            <a  href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBINh5V3dkZec-vvLpd_O7nO2dv5M2yZd7k5C82LFFfQFbKrPQrL4QCTazWJ2GoffbVJyDQBoEcwCvhwNGl4BV9elaX-qqQoQY5pQZK" target="_blank"><img alt="LinkedIn" border="0" class="light-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/2b32fbb2-e501-4ce3-bac8-9f6e89e92376.png" style="display:inline-block; border-style:none; height:auto; width: 32px;" width="32"> <!--[if !mso]><!--><img alt="LinkedIn" class="dark-img" src="https://image.comms.canon-europe.com/lib/fe901372706c017e74/m/1/17c6beb9-cff2-456e-9354-520005a4140c.png" style="display:none" width="32"> <!--<![endif]--> </a>
                                        </td><!-- -->
                                    </tr>
                                </table>
                            </td><!-- --><!-- END BLOCK RIGHT -->
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="padding-top: 15px; font-size: 1px; line-height: 1px;">
                    &nbsp;</td>
            </tr>
        </table>
        <!-- Footer SOCIALS TOP : END -->
        <!--  -->
        <!-- Footer BOTTOM NAV : BEGIN -->
        <table align="left" border="0" cellpadding="0" cellspacing="0" id="content-4b4f54" role="presentation" style="width:100%; max-width:600px; background-color: #4b4f54;" width="100%">
            <tr>
                <td style="padding-top: 15px; font-size: 1px; line-height: 1px;">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="left" class="canvas-padding-mobile" style="padding: 0px 50px">
                    <!-- CENTER SECTION  : BEGIN -->
                    <table border="0" cellpadding="0" cellspacing="0" role="presentation" width="100%">
                        <tr>
                            <td align="center" class="content-ffffff column font_navigation" style="text-transform: uppercase; font-size: 14px; line-height: 18px; font-weight: 600; font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; color: #ffffff;" width="100%">
                                <center>
                                    <!--    -->
                                    <a  class="content-ffffff font_navigation" data-linkto="other" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBJeGshX-QSyuilYXH1Sy9ZCcJhpZ3dsI2nbP6fhYL2Pkw4nIE84BsGMn7NqFQ-LtZpia2trq_1Av0T7N5ecDCZMXuQGyNjCYxT4Z-V" style="display:inline-block;font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 14px; line-height: 18px; font-weight: 600; color: #ffffff; text-decoration: none; text-transform: uppercase;" target="_blank">Account </a> <!--  -->
                                    <!--    -->
                                    <span>&nbsp; &bull; &nbsp;</span>
                                    <a  class="content-ffffff font_navigation" data-linkto="other" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBKvmlUdzNbf3Ts7tOskTE6HFd2F5O-YNU8OzCjEJsMYgdlneQrbysVx60BBVM9xpydFMSM4dpsqzk44-DYVxUW7LzeLHNv86N7nltN" style="display:inline-block;font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 14px; line-height: 18px; font-weight: 600; color: #ffffff; text-decoration: none; text-transform: uppercase;" target="_blank">Canon Club </a> <!--  -->
                                    <!--    -->
                                    <span>&nbsp; &bull; &nbsp;</span>
                                    <a  class="content-ffffff font_navigation" data-linkto="other" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBLIUpSbCqN_m8NpX_z08gFur8NIpX0HTJy2a0dPyl-7aufLLpZf0oiZT-MkAgektMqWdjU8hncdvKNLFP4J6bib8AYgsLkOAFUcKlJ" style="display:inline-block;font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 14px; line-height: 18px; font-weight: 600; color: #ffffff; text-decoration: none; text-transform: uppercase;" target="_blank">Support </a> <!--  -->
                                    <!--    -->
                                    <span>&nbsp; &bull; &nbsp;</span> <a  class="content-ffffff font_navigation" data-linkto="other" href="https://click.comms.canon-europe.com/?qs=ABB7InYiOjEsImQiOjUwMTR9AAcAAAAAByvRGJBMqJqR0j5JLHB8gPGEMv0BjN1xRRZ7z0XxdyWvY46lxdY5I76c9kWOFcunxz80sv2BIxtAzXZVB87MjeqybdlS6eC7PEBNbRcOhnrt" style="display:inline-block;font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 14px; line-height: 18px; font-weight: 600; color: #ffffff; text-decoration: none; text-transform: uppercase;" target="_blank">Apps </a> <!--  -->
                                    <!--  -->
                                    <!--  -->
                                    <!--  -->
                                    <!--  -->
                                    <!--  -->
                                    <!--  -->
                                </center>
                            </td>
                        </tr>
                    </table><!-- CENTER SECTION  : END -->
                </td>
            </tr>
            <tr>
                <td style="padding-top: 15px; font-size: 1px; line-height: 1px;">
                    &nbsp;</td>
            </tr>
        </table>
        <!-- -->
        <!-- Footer BOTTOM NAV : END  -->
        <!-- Footer FINEPRINT: BEGIN -->
        <!--  -->
        <table align="left" border="0" cellpadding="0" cellspacing="0" class="content-wrapper darkmode-bgcolor" id="content-000000" role="presentation" style="width:600px; background-color:#ffffff" width="600">
            <tr>
                <td style="padding-top: 15px; font-size: 1px; line-height: 1px;">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="canvas-padding-mobile" style="padding: 0px 50px">
                    <table align="left" border="0" cellpadding="0" cellspacing="0" role="presentation" style="width:100%;max-width:600px" width="100%">
                        <tr>
                            <td align="left" class="content-ffffff" style="font-family: 'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; font-size: 12px; line-height: 15px; font-weight: 400; color: #000000;">
                                <!--  -->
                                 Het Canon Club puntensaldo is gemeten vanaf het moment dat de e-mail is verzonden.<br>
                                <br>
                                <!-- --> <!-- -->
                                 <!-- CONTENT M99 START -->
                                Deze actie is geldig in de Canon Store tot de vermelde datum en geldt niet in combinatie met andere aanbiedingen. Zolang de voorraad strekt.  Producten en aanbiedingen kunnen per markt verschillen.  <br>
                                <!-- CONTENT M99 END -->
                                <br>
                                <!-- -->
                                Deze e-mail is automatisch gegenereerd. Beantwoord niet naar dit e-mailadres – alle reacties komen in een onbeheerde mailbox terecht en worden niet behandeld. Als je je op enig moment wilt afmelden voor onze marketingberichten, doe dit dan <a href='https://sfmc-cp.canon-europe.com/unsubscribe_communication?t=003j000000xch5kAAA' title='unsubscribe' target='_blank' style='color: #000000; text-decoration: underline;'>hier</a> en volg de instructies. <br> Deze e-mail is verzonden door Canon Europa NV, Bovenkerkerweg 59, 1185 XB Amstelveen, Nederland. <br> www.canon-europe.com ingeschreven in het handelsregister Amsterdam onder nummer 33166721 <br> © Canon Europa N.V. 2026
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="padding-top: 15px; font-size: 1px; line-height: 1px;">
                    &nbsp;</td>
            </tr>
        </table><!-- --><!-- Footer FINEPRINT: END --></td></tr></table>
                                <!-- FOOTER: END -->
                            </td>
                        </tr>
                    </table>
                    <!-- Email Body : END -->
                </div>
            </center>
            <img src="https://click.comms.canon-europe.com/open.aspx?QTCHOZDNYENUZJ252M2MNOLXGU.70246&d=70246&bmt=0" width="1" height="1" alt="">
        </body>

        </html>
        """;
}
