using CommunityToolkit.Mvvm.ComponentModel;

namespace Imapster.HtmlViewer.Demo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _html =
        """
        <!DOCTYPE html PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN" "http://www.w3.org/TR/html4/loose.dtd">
        <html lang="en"><head><meta http-equiv="Content-Type" content="text/html; charset=UTF-8"><meta name="ROBOTS" content="NOINDEX, NOFOLLOW"><meta name="referrer" content="no-referrer">
            <style>
   
           @font-face{font-family:AdihausDIN;src:url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/AdihausDIN-Regular.woff2) format('woff2'),url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/AdihausDIN-Regular.ttf) format('truetype');font-weight:400;font-style:normal;font-display:swap;mso-font-alt:Arial}
            @font-face{font-family:AdihausDIN;src:url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/AdihausDIN-Bold.woff2) format('woff2'),url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/AdihausDIN-Bold.ttf) format('truetype');font-weight:700;font-style:normal;font-display:swap;mso-font-alt:Arial}
            @font-face{font-family:AdineuePRO;src:url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/adineuePRO-Regular.woff2) format('woff2'),url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/adineuePRO-Regular.woff) format('woff');font-weight:400;font-style:normal;font-display:swap;mso-font-alt:Arial}
            @font-face{font-family:AdineuePRO;src:url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/adineuePRO-Bold.woff2) format('woff2'),url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/adineuePRO-Bold.woff) format('woff');font-weight:600;font-style:normal;font-display:swap;mso-font-alt:Arial}
      
        @media screen and (max-width:640px){.net-footer-logo-v2{padding-right:27px!important;}
        .mobile-footer-padding-block{padding:27px 20px!important;}.mobile-footer-padding-block-wave2{padding:27px 27px!important;}
        .mobile-privacy-transactional{width:50%!important;display:inline-block!important;padding-bottom:13px!important;}
        .mobile-footer-padding-privacy-block{padding:27px 20px 13px 20px!important;}
        .mobile-footer-padding-privacy-block-wave2{padding:27px 27px 13px 27px!important;}
        }
         @media screen and (max-width:639px){
        .container{width:100%!important}.resizeImg{width:100%}.resizeImg80{width:80%!important}
        div.hideDesktop{display:block!important;margin:0;padding:0;overflow:visible!important;width:auto!important;height:auto!important;max-height:inherit!important}img.hideDesktop{display:block!important;margin:0;padding:0;overflow:visible!important;width:100%!important;height:auto!important;max-height:inherit!important}tr.show-mobile{display:block!important}.show-mobile{display:block!important;width:auto!important;max-height:inherit!important;overflow:visible!important;float:none!important}
        .reset-height{height:auto!important}.autoheight{height:auto!important}.text{width:100%!important;height:auto!important}.responsive-banner-image{width:100%!important}.hideMobile{display:none!important}
        .templateColumns{width:320px!important}.templateColumns100{width:100%!important}.templateColumnContainer{display:block!important;width:100%!important}
        table.mobile-center-table{text-align:center!important;margin:auto!important}img.reszeImg80_3_2d{width:80%!important}.resetheight{height:auto!important}.hideMobile{display:none!important}.showMobile{display:block!important}table.showMobile{display:table!important;width:100%!important;height:100%!important}}
        @media screen and (max-width:480px){.responsive-banner-image{width:100%!important}.hideDesktop{display:block!important}.hideMobile{display: none!important;}}
        @media screen and (max-width:414px){.responsive-banner-image{width:100%!important}.net-footer-logo-v2{padding-right:27px!important}.net-footer-logo-v2 img{max-width:40px!important;}}
        @media screen and (max-width:320px){.net-footer-logo-v2{padding-right:27px!important}.net-footer-logo-v2 img{max-width:32px!important}}

            </style>
            <title>adidas
            </title>
            <meta name="viewport" content="initial-scale=1.0">    
            <!-- So that mobile webkit will display zoomed in -->
            <meta name="format-detection" content="telephone=no"> 
            <!-- disable auto telephone linking in iOS -->
            </head>
            <!--  -->
          <body style="margin:0; padding: 0; background-color:#ffffff" bgcolor="#ffffff" leftmargin="0" topmargin="0" marginwidth="0" marginheight="0">
            <style type="text/css">
        div.preheader 
        { display: none !important; } 
        </style>
        <div class="preheader" style="font-size: 1px; display: none !important;"></div><table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!-- -->

        <div style="display:none;">
    
        </div></td></tr></table><table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!--  --></td></tr></table><table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!--  -->
        </td></tr></table>
            <!---->
            <div style="font-size:0px;line-height:1px;mso-line-height-rule:exactly;display:none;max-width:0px;max-height:0px;opacity:0;overflow:hidden;mso-hide:all;">
              Heb je de Black Friday Sale al bekeken?
            </div>
            <img src="https://click.link.adidas.com/open.aspx?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivVLko5lmvTqWGTgAjoBotRNv5yiYXyDsSQDiUPYqe1osN9bcOv9T4ExMEbpxHsP1rf37lhsCFiJQyl-ITmOQ&d=10210&bmt=0" width="1" height="1" alt="">
            <!---->
            <!---->
            <!---->
            <!-- For Yahoo Android App  -->
                <style>
           @font-face{font-family:AdihausDIN;src:url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/AdihausDIN-Regular.woff2) format('woff2'),url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/AdihausDIN-Regular.ttf) format('truetype');font-weight:400;font-style:normal;font-display:swap;mso-font-alt:Arial}
            @font-face{font-family:AdihausDIN;src:url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/AdihausDIN-Bold.woff2) format('woff2'),url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/AdihausDIN-Bold.ttf) format('truetype');font-weight:700;font-style:normal;font-display:swap;mso-font-alt:Arial}
            @font-face{font-family:AdineuePRO;src:url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/adineuePRO-Regular.woff2) format('woff2'),url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/adineuePRO-Regular.woff) format('woff');font-weight:400;font-style:normal;font-display:swap;mso-font-alt:Arial}
            @font-face{font-family:AdineuePRO;src:url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/adineuePRO-Bold.woff2) format('woff2'),url(https://s3-eu-west-1.amazonaws.com/adidas-adl/foundation/dist/adidas/assets/fonts/adidas/adineuePRO-Bold.woff) format('woff');font-weight:600;font-style:normal;font-display:swap;mso-font-alt:Arial}

        @media screen and (max-width:640px){.net-footer-logo-v2{padding-right:27px!important;}
        .mobile-footer-padding-block{padding:27px 20px!important;}.mobile-footer-padding-block-wave2{padding:27px 27px!important;}
        .mobile-privacy-transactional{width:50%!important;display:inline-block!important;padding-bottom:13px!important;}
        .mobile-footer-padding-privacy-block{padding:27px 20px 13px 20px!important;}
        .mobile-footer-padding-privacy-block-wave2{padding:27px 27px 13px 27px!important;}
        }
         @media screen and (max-width:639px){
        .container{width:100%!important}.resizeImg{width:100%}.resizeImg80{width:80%!important}
        div.hideDesktop{display:block!important;margin:0;padding:0;overflow:visible!important;width:auto!important;height:auto!important;max-height:inherit!important}img.hideDesktop{display:block!important;margin:0;padding:0;overflow:visible!important;width:100%!important;height:auto!important;max-height:inherit!important}tr.show-mobile{display:block!important}.show-mobile{display:block!important;width:auto!important;max-height:inherit!important;overflow:visible!important;float:none!important}
        .reset-height{height:auto!important}.autoheight{height:auto!important}.text{width:100%!important;height:auto!important}.responsive-banner-image{width:100%!important}.hideMobile{display:none!important}
        .templateColumns{width:320px!important}.templateColumns100{width:100%!important}.templateColumnContainer{display:block!important;width:100%!important}
        table.mobile-center-table{text-align:center!important;margin:auto!important}img.reszeImg80_3_2d{width:80%!important}.resetheight{height:auto!important}.hideMobile{display:none!important}.showMobile{display:block!important}table.showMobile{display:table!important;width:100%!important;height:100%!important}}
        @media screen and (max-width:480px){.responsive-banner-image{width:100%!important}.hideDesktop{display:block!important}.hideMobile{display: none!important;}}
        @media screen and (max-width:414px){.responsive-banner-image{width:100%!important}.net-footer-logo-v2{padding-right:27px!important}.net-footer-logo-v2 img{max-width:40px!important;}}
        @media screen and (max-width:320px){.net-footer-logo-v2{padding-right:27px!important}.net-footer-logo-v2 img{max-width:32px!important}}
            </style>
            <!-- For Yahoo Android App -->
            <table border="0" width="100%" height="100%" cellpadding="0" cellspacing="0" align="center">
              <!-- ************************ BEGIN RENDER HEADER ************************ -->
              <tr>
                <td align="center" valign="top" >
                  <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner"><!-- -->


        <table width="100%" height="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td align="center" valign="center" style="background-color:#ffffff;" bgcolor="#000000">
                    <table width="640" class="container" style="background-color:#ffffff;height:27px; " bgcolor="#ffffff" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                    
                            <td name="preheader-gear-text" id="preheader-gear-text" align="left" class="hideMobile" valign="center" style="font-family: Noto Sans; font-size: 14px;font-weight: 400;line-height:22px;padding-top:4px; padding-bottom:3px;">
                                <a name="preheader-gear-link" id="preheader-gear-link" style="color:  #767677; text-decoration: underline;white-space:nowrap;" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivVVGL97GdAjXZn-bBdFFZso4GGCaZyg-0eTiv0YxWb5NsbpmPHkWZWom-2JoqhXnLWNRBrZDlidBNglllf8RYNpQ_mVGmgt-HmoET" target="_blank"  _label="preheadersnippetlink0">Scoor als eerste tot wel 50% korting</a>
                            </td>
                            <td name="preheader-VAWPText-text" id="preheader-VAWPText-text" align="right" class="hideMobile" valign="center" style="padding-top:4px; padding-bottom:3px;">
                                <a name="preheader-VAWPText-link" id="preheader-VAWPText-link" class="preheader" style="color:#767677; text-decoration: underline; font-family: Noto Sans; font-size: 14px;font-weight: 400;line-height:22px;text-align: right;white-space:nowrap;" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivV22-8ysE3UODDC_-Pr9rdxWa8SaBqA0EeoGAbg5GXHkAdBl9HkYlcoFjSiYCMzW03oJGKr3Xk1YoRpRIki82SiYEtHNiJyo" target="_blank"  _label="View_Email_Online">Bekijk deze e-mail online</a>
                            </td>
                    
                        </tr>
                        <tr>
                            <td class="show-mobile preheader" style="display:none;mso-hide:all; padding-top:4px; padding-bottom:3px" name="preheader-VAWPText-text" id="preheader-VAWPText-text" align="center" valign="center">
                                <a name="preheader-VAWPText-link" id="preheader-VAWPText-link" class="preheader" style="color:#767677; text-decoration: underline; font-family: Noto Sans; font-size: 14px;font-weight: 400;line-height:22px;white-space:nowrap;" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivWFkgzD4dQbUZwpxqfaEx412HLk8XOY2h84G_IxaKusmfuR1H-6Ss6EDIMaBMBTgHRtwpRyRYtofhckN63sCRWvLVScHNQyw" target="_blank"  _label="View_Email_Online">Bekijk deze e-mail online</a>
                            </td>    
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        </td></tr></table>
          
                </td>
              </tr>
              <tr>
                <td align="center" valign="top" >
                  <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!--  --></td></tr></table><table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <table width="100%" height="100%" cellspacing="0" cellpadding="0">
            <tr>
                <td align="center" valign="top" bgcolor="#FFFFFF">
                    <table width="640" class="container" bgcolor="#FFFFFF" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="center" valign="top">
                                <table align="center" width="100%" border="0" cellspacing="0" cellpadding="0" style="padding:24px 0 24px 0">
                                    <tr align="center">
                                        <td align="center" valign="center" style="display: inline;">                          
                                            <!---->
                                            <a name="header-adidas-logo-link" id="header-adidas-logo-link" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivWcgU1ypoC3n2C_VP3Eu2eknelAwV7tO5tMz2EAmj9rksuhdaDJ1YtePULnYgWFVC-LnZJbH0txxzJDL8nr0-dcVmkH_l4KB79Ezk" target="_blank"  style="text-decoration:none;" _label="AdidasLogo">
                                                <img width="38" height="24" name="header-adidas-logo-image" id="header-adidas-logo-image" class="hide-in-dark-mode" style="width:38px !important;height:24px !important;" alt="Ga naar de adidas-homepage" src="https://image.staging.link.adidas.com/lib/fe6515707c62007e7715/m/96/d6daa093-30d6-4681-a62d-1fb174c2d28b.png" border="0">
                                            </a>&nbsp;
                                            <!-- -->     
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table></td></tr></table>
          
                </td>
              </tr>
              <tr>
                <td align="center" valign="top">
                  <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!---->




   
            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                <!-- Start of DesktopView -->
                <tr class="hideMobile">
                    <td align="center" valign="top" bgcolor="#ffffff">
                        <table width="640" class="container" bgcolor="#ffffff" border="0" cellspacing="0" cellpadding="0" style="mso-padding-alt:0px 0px 40px 0px;">
                            <tr>
                                <td align="left" valign="top" style="padding-left:20px; padding-right:20px;">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="0" style="border-top: 1px solid #C6C6C6;border-bottom: 1px solid #C6C6C6; margin-bottom:40px;">
                                        <tr>
                                            <td align="left" valign="top" class="mobile-padding-20" style="padding:16px 0px 13px 0px;">
                                                <table width="100%" align="left" class="col" border="0" cellspacing="0" cellpadding="0">
                                                    <tr>
                                                        <td width="15%" style="padding-left:16px ">
                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                <tr>
                                                                    <td name="Bodytext1" id="Bodytext1" align="left" style="font-family:AdihausDIN, Noto Sans, sans-serif;font-size: 16px;color:#000000;letter-spacing: normal;font-weight:700;line-height:22px;white-space: nowrap;">
                                                                    <b>NIVEAU</b>
                                                                        <a name="CurrentLevel" id="CurrentLevel"  style="padding-left:0px;text-decoration:none;padding-right:5px; font-family:AdihausDIN, Noto Sans, sans-serif;font-size: 16px;color: #000000;line-height: 22px;font-weight: 700;" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivWsNQBcwZ50heTtAMe7BNNgD87ykM3RuIs9pNQk-kv7mYGYhbmPobu1fY8XpXIU8FHdaJmQYAz8g_9lffE-ZCqNI_loFvgjPdvLDX">
                                                                        1
                                                                        </a>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td width="auto" align="left" style="padding-left:12px;mso-padding-alt:0px 0px 0px 12px;">
                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                <tr align="left">
                                                                    <td align="left">
                                                                        <img align="center" height="17" width="17" src="https://image.staging.link.adidas.com/lib/fe6515707c62007e7715/m/110/cc57a950-573b-40d7-91f6-f59c435298a5.png" alt="" style="height:17px;width:17px;">
                                                                    </td>
                                                                    <td name="CurrentPoints" id="CurrentPoints" align="left" style="padding: 0px 0px 0px 12px;font-family:AdihausDIN, Noto Sans, sans-serif;font-weight:700; font-size:16px; color:#000000;line-height:22px;mso-line-height-rule: exactly;mso-padding-alt:0px 0px 0px 12px;">
                                                                    0
                                                                    </td>
                                                                    <td name="BodyText2" id="BodyText2" align="left" style="padding: 0px 0px 0px 12px;font-family:AdihausDIN, Noto Sans, sans-serif;font-size:16px; color:#000000;font-weight:400;line-height:22px;mso-line-height-rule: exactly;white-space: nowrap;">
                                                                    Punten te besteden
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td width="43%">
                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                <tr>
                                                                    <td name="FirstName" id="FirstName" align="right" style="padding: 0px 0px 0px 60px;font-family:AdihausDIN, Noto Sans, sans-serif;font-size:16px; color:#000000;line-height:22px;white-space: nowrap;">
                                                            

                                                                    COLIN &nbsp;
                                                                    </td>
                                                                    <td align="right" width="14%" style="padding-right:23px">
                                                                        <a name="AccountLogo" id="AccountLogo"  href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivWw02ktRAgfIaf-1aTTiK3vYU-uHYuB1Z3PKPUNrLSwVdt7vrjCRearRWUp2fWFt6AFk0A46H6wI0ZfynVcGnI_ccflPKLRGk8KwS" target="_blank">
                                                                            <img src="https://image.staging.link.adidas.com/lib/fe6515707c62007e7715/m/110/67d93781-8965-4ca9-9a72-24771f606d06.png" alt="Ga naar Mijn account" height="24" width="24" style="height:24px;width:24px;">
                                                                        </a>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <!-- End of DesktopView -->

                <!-- Start of MobileView -->
                <!--[if !mso]><!-->
                <tr class="showMobile" style="display: none;">
                    <td class="showMobile" align="center" valign="top" bgcolor="#ffffff" style="padding-left:20px; padding-right:20px;">
                        <table border="0" border-spacing="0" width="100%" cellpadding="0" cellspacing="0" class="container" bgcolor="#ffffff" style="border-top: 1px solid #C6C6C6;border-bottom: 1px solid #C6C6C6; margin-bottom:40px;mso-padding-alt:0px 0 40px 0;">
                            <tr>
                                <td align="centre" valign="top" class="container" style="padding: 16px 0px 13px 0px" width="420">
                                    <table border="0" border-spacing="0" cellpadding="0" cellspacing="0" width="100%" class="container">
                                        <tr>
                                            <td width="12%">
                                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                    <tr>
                                                        <td width="20%">
                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                <tr>
                                                                    <td name="Bodytext1" id="Bodytext1" align="center" style="font-family:AdihausDIN, Noto Sans, sans-serif;font-size: 16px;color:#000000;font-weight:700;line-height:22px;white-space: nowrap;">
                                                                    <b>NIVEAU</b>
                                                                        <a name="CurrentLevel" id="CurrentLevel" align="center"  style="text-decoration:none; font-family:AdihausDIN, Noto Sans, sans-serif;font-size: 16px;color: #000000;line-height: 22px;font-weight: 700;" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivXMO_gIumaAAAGnp0qXYZciftD97WV4YHLpfHkWOdgYwk3MB0xyAKdOZy5XWwROq-bJnBqvsrtzULG05oi0k1U4iiFalCgaThmafo">
                                                                        1
                                                                        </a>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td width="12%">
                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                <tr>
                                                                    <td align="left" style="padding-right: 12px;padding-left: 12px">
                                                                        <div style="max-width: 100%; width: 15px; height: 15px;">
                                                                            <img src="https://image.staging.link.adidas.com/lib/fe6515707c62007e7715/m/110/3fe183ac-1f44-41a9-86a4-4929a2610275.png" style="width: 100%; height: auto; display: block;" alt="">
                                                                        </div>
                                                                    </td>
                                                                    <td name="CurrentPoints" id="CurrentPoints" align="left" style="padding: 0px 0px 0px 0px;font-family:AdihausDIN, Noto Sans, sans-serif;font-weight:700; font-size:16px; color:#000000;line-height:22px;mso-line-height-rule: exactly;"> 0
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td width="55%">
                                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                <tr>
                                                                    <td align="right" style="padding-right:12px">
                                                                        <a name="AccountLogo" id="AccountLogo"  href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivXUcZu8S8prAZrJIs0AWeDjwhPknKJhYe43guHpXVZ7OfplIUEHG5yfXvvEYvMqA72pAyIN5CPLh65KcPUWg_TKPH9o3VYfVhDMtM" target="_blank">
                                                                            <img src="https://image.staging.link.adidas.com/lib/fe6515707c62007e7715/m/110/bea224ec-6264-40d3-9fa2-b36e72618459.png" alt="Ga naar Mijn account" style="height:24px;width:24px;" height="24" width="24">
                                                                        </a>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <!--<![endif]-->
                <!-- End Of Member Block -->
            </table>
   




        </td></tr></table><table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!---->

        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!--     -->

        <table width="100%" height="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td align="center" valign="center" style="">
                    <table width="640" class="container" style="height:auto;width:640px;background-color:#ffffff;" bgcolor="#ffffff" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="center" valign="center">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0" style="padding: 0px 0px 0px 0px;">
                         
                           
                                    <tr align="center">
                                        <td align="center" valign="center">
                                            <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!--       -->
          <!-- HeroImage desktop-->

    
        <table class="hideMobile" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                      <tr class="hideMobile">
                              <td style="width:100%;height:100%" width="100%" height="100%" align="center">
                <table class="hideMobile" width="100%" style="min-width:100%" cellspacing="0" cellpadding="0" border="0">
                               <tr class="hideMobile">
                                    <td>
                                        <table width="100%" style="height:auto;padding-top:0px;" cellspacing="0" cellpadding="0" border="0" align="center">
                                            <tr>
                                                <td valign="top" align="center" width="100%" height="100%" style="width:100%;height:100%;">
                                                  <!-- Deep link implementation Start SFMC99726  -->
                                           
                                                      <a class="--desktop-HeroImageLink" id="--desktop-HeroImageLink" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivXjpvNprYDNHG23kn45lv9pMV9fxpIXug5mQxxEh_260v-skrWppELEzgYUyF13NT6kXFynUCxVWU9S0guXlTAC3c_nVppzvHM2Uu" target="_blank" _urltype="11" _label=""  >
                                               
                                                        <img name="HeroImage" id="--desktop-HeroImage" style="display:block; max-width:100%; max-height:100%;" src="https://image.link.adidas.com/lib/fe5b15707c610c797010/m/1/f7008e5c-de3a-4643-8901-294ada81e00b.png" alt="Krijg als eerste tot wel 50% korting" border="0" align="absmiddle" max-width="100%" max-height="100%" width="640">
                                                     </a>
                                          
                                        <!-- Deep link implementation END SFMC99726  -->
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                 </table>
                        </td>
          </tr>

        </table>


            <!-- End HeroImage desktop-->

           <!-- HeroImage mobile-->
    
                <!--[if !mso]><!-->

                <table class="show-mobile" style="display:none;padding-top:0px;" width="100% !important" height="auto" cellspacing="0" cellpadding="0" border="0" align="">
                                <tr>
                                    <td width="480px">
                                        <table style="height:auto; margin-left: auto;                                 margin-right: auto; " cellspacing="0" cellpadding="0" border="0" align="center">
                                            <tr>                                       
                                                <td align="center">
                                                  <!-- Deep link implementation Start SFMC99726  -->
                                                    <a class="HeroImage-link" name="--mobile-HeroImage-Link" id="--mobile-HeroImage-Link" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivX4h3T4JCmb3RymJWeIl5TzEpiiCJB26MnAmQbJLAnfdq8CO8nm6m5RUKy2dqFSwpSJ5HPQYH26_hbXziRhhZ6V69b9pCZl_3JpR4" target="_blank" _urltype="11" _label=""  >
                                                        <img name="HeroImage" id="--mobile-HeroImage" style="display: block;width:100%;margin-left: auto;                                                 margin-right: auto;" src="https://image.link.adidas.com/lib/fe5b15707c610c797010/m/1/5230c7df-5498-421a-be11-a697c273ff31.png" alt="Krijg als eerste tot wel 50% korting" border="0" align="center" class="resizeImg">
                                                     </a>      
                                          
                                   <!-- Deep link implementation END SFMC99726  -->
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                <!--<![endif]-->
    
            <!-- END HeroImage mobile -->
        </td></tr></table>
                                        </td>
                                    </tr>
                            
                                    <tr>
                                        <td align="center" valign="center">
                                            <table width="100%" border="0" cellspacing="0" cellpadding="0" style="padding: 0px 0px 0 0px;">
                                        

                                        
                                                <tr align="center">
                                                    <td align="center" valign="center">
                                                        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">

  
          <!-- Title desktop-->


                    <table class="hideMobile" style="border:  ;" width="100%" height="auto" cellspacing="0" cellpadding="0" bgcolor="" align="center">
                        <tr class="hideMobile">
                            <td style="width:100%;" width="100%" align="center">
                                <table style="width:100%; padding: 40px 0px 0px 0px;max-width:640px;" width="100%" cellspacing="0" cellpadding="0" border="0" align="center">
                                    <tr style="font-size:38px; line-height:38px; font-family:'adineuePRO','Noto Sans', sans-serif; font-weight:400; color:#111111; text-decoration:none; letter-spacing:1px;">
                                        <td name="--desktop-text" id="--desktop-text" valign="center" align="left" style="text-align:left;">                                                                       Krijg als eerste tot wel 50% korting
                                        </td>
                                    </tr>
                                </table> 
                            </td>
                        </tr>
                    </table>                   
              <!-- End Title desktop--> 

              <!-- Title Mobile--> 
              <!--[if !mso]><!-->
                <table class="show-mobile" style="display:none;margin-top:40px;" width="100%" height="auto" cellspacing="0" cellpadding="0" bgcolor="" align="left">   
                        <tr>
                               <td width="590px" align="left">         
                                     <table cellspacing="0" cellpadding="0" border="0" style="padding: 0px 12px 0px 12px;">          
                                       <tr style="padding:14px 14px 14px 14px; font-size:38px; line-height:38px; font-family:'adineuePRO','Noto Sans', sans-serif; font-weight:400; color:#111111; text-decoration:none; letter-spacing:1px" align="left">                                                     
                                               <td name="--Mobile-text" id="--Mobile-text" valign="center" align="left" style="text-align:left;">     
                                                   Krijg als eerste tot wel 50% korting
                                               </td>
                                          </tr>
                                 </table>
                             </td>
                        </tr>
               </table>
               <!--<![endif]-->     
           <!-- End Title Mobile--> 
        </td></tr></table>
                                                    </td>
                                                </tr>
                                        

                                        
                                                <tr align="center">
                                                    <td align="center" valign="center">
                                                        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">

  
          <!-- Text desktop-->

                   <table class="hideMobile" style="border:  ;margin-bottom:;" width="100%" height="auto" cellspacing="0" cellpadding="0" bgcolor="" align="center">
                      <tr class="hideMobile">
                             <td>
                                    <table style="width:100%;padding: 40px 0px 0px 0px;max-width:640px;" width="100%" cellspacing="0" cellpadding="0" border="0" align="center">
                           
                                           <tr style="padding:15px 20px 27px 20px; font-size:16px; line-height:22px; font-family:AdihausDIN,Noto Sans, sans-serif; font-weight:400; color:#111111; letter-spacing:0px;mso-padding-alt:40px 0px 0px 0px;mso-margin-alt:0px 0px 0px 0px;">  
                              
                                                 <td dir="" name="--desktop-text" id="--desktop-text" valign="top" align="left">
                                                
                                                      Het wachten is voorbij! Onze Black Friday Sale voor adiClub-leden is begonnen. Shop als eerste met tot wel 50% korting op stijlvolle looks en performance gear. Deze aanbieding begint op 16/11/26 en eindigt op 30/11/26.
                                                 </td>
                                          </tr>
                                   </table> 
                              </td>
                        </tr>
                   </table>
                                      
              <!-- End text desktop-->  

              <!-- Text Mobile--> 
    
              <!--[if !mso]><!-->
                <table class="show-mobile" style="display:none;margin-top:40px;" width="100%" height="auto" cellspacing="0" cellpadding="0" bgcolor="" align="left">
                       <tr>
                             <td style="width:590px;">           
                                  <table style="width:100%; padding: 0px 12px 0px 12px;" cellspacing="0" cellpadding="0" border="0" align="left">                  
                                            <tr style="padding:15px 20px 27px 20px; font-size:16px; line-height:22px; font-family:AdihausDIN,Noto Sans, sans-serif;font-weight:400; color:#111111; letter-spacing:0px">
                                      
                                                   <td dir="" name="--Mobile-text" id="--Mobile-text" valign="center" align="left">  
                                          
                                                       Het wachten is voorbij! Onze Black Friday Sale voor adiClub-leden is begonnen. Shop als eerste met tot wel 50% korting op stijlvolle looks en performance gear. Deze aanbieding begint op 16/11/26 en eindigt op 30/11/26.
                                     
                                                 </td>
                                           </tr>
                                 </table>
       
                             </td>
                        </tr>
               </table>
               <!--<![endif]-->     
  
           <!-- End Text Mobile-->  
        </td></tr></table>
                                                    </td>
                                                </tr>
                                        

                                        
                                                <tr align="center">
                                                    <td align="center" valign="center">
                                                        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">

        <!--        -->

            <!-- CTA desktop-->
    
                <table class="hideMobile" style="width:100%;max-width:640px;" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                    <tr>
                        <td>
                            <table class="hideMobile" style="width:100%; padding-top:40px;background-color:#ffffff" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                                <tr>
                                    <td>
                                      <!-- Deep link implementation Start SFMC99726  -->
                                      <!--[if mso]>                                 <table style="float:left;border-collapse: collapse; border-spacing: 0;" height="auto" cellspacing="0" cellpadding="0" border="0" bgcolor="#111111" align="left">                                   <tr>                                     <td style="border:#ffffff 0px solid; margin:0px 0px 40px 0px;" valign="middle" align="left">                                       <table cellspacing="0" cellpadding="0" border="0" style="mso-line-height-rule: exactly; line-height: 16px;" align="center">                                         <tr>                                           <td valign="middle" align="left" dir="" style="mso-padding-alt:14px   14px 20px; mso-line-height-rule: exactly; line-height: 16px;">                                             
        <a name="--desktop-CTA" id="desktop-CTA" href="https://www.adidas.nl/heren-black_friday" target="_blank" _urltype="11" _label="CTA" alias="CTA" mc-deep-link="true" dir="" style="display:block; mso-line-height-rule:exactly; line-height:16px; font-size:14px; font-family:AdihausDIN,Noto Sans, sans-serif; font-weight:700; color:#ffffff; text-align:left; text-transform:uppercase; letter-spacing:2px; text-decoration:none; mso-text-decoration:none; text-underline:none;"><span style="text-decoration-line:none; text-decoration:none; text-underline:none; color:#ffffff;">Shop heren</span></a>                                           </td>                                                                                      <td valign="middle" align="right" style="mso-padding-alt:14px 20px 14px 15px; font-size:0px; mso-line-height-alt:0; mso-line-height-rule: exactly; line-height: 16px;">                                             
        <a name="--desktop-CTA-arrow" id="desktop-CTA-arrow" href="https://www.adidas.nl/heren-black_friday" target="_blank" _urltype="11" _label="CTA" alias="CTA" mc-deep-link="true" style="display:block; font-size:0px; text-decoration:none; mso-text-decoration:none;"><img style="display:block;" src="http://image.link.adidas.com/lib/fe6515707c62007e7715/m/3/b0c011a2-d468-414b-a8a2-8595b3ec7b34.jpg" alt="" border="0" align="absmiddle"></a>                                           </td>                                                                                    </tr>                                       </table>                                     </td>                                   </tr>                                 </table>                                 <![endif]-->
                                        <!--[if !mso]><!-->
                                        <a name="--desktop-CTA" id="desktop-CTA" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivYCSxBCOrU5sStfDoUhTp5yZzsDfcLKYPUMfa86ERT-OTeNuJCeK2IXCcCuwRlBJ2I4aAdHReHBebDjck0_LnNGbzrIjo4vIBFryy" target="_blank" _urltype="11" _label="CTA"  style="text-decoration-line:none;text-decoration:none;" >
                                            <table class="hideMobile" style="float:left;border-collapse: collapse; border-spacing: 0;" height="auto" cellspacing="0" cellpadding="0" border="0" bgcolor="#111111" align="left">
                                                <tr class="hideMobile">
                                                    <td width="100%" style="border:#ffffff 0px solid; margin:0px 0px 40px 0px;width:100%;" align="left">
                                                        <table style="width: 100%; padding:14px 20px 14px 20px;mso-line-height-rule: exactly; line-height: 16px;" cellspacing="0" cellpadding="0" border="0" align="center">
                                                            <tr>
                                                                <td name="--desktop-text" id="--desktop-text" style="mso-line-height-rule: exactly; line-height: 16px;font-size:14px; font-family: AdihausDIN,Noto Sans, sans-serif; font-weight: 700; color:#ffffff; text-align: left; text-transform: uppercase; letter-spacing:2px;text-decoration-line:none;text-decoration:none;" valign="middle" align="left" dir="">
                                                                    Shop heren
                                                                </td>
                                                        
                                                                <td style="font-size: 0px; mso-line-height-alt: 0;padding-left:15px; text-decoration:none;mso-line-height-rule: exactly; line-height: 16px;" valign="middle" align="right">
                                                                    <img name="--desktop-arrowImage" id="--desktop-arrowImage" style="display: block;" src="http://image.link.adidas.com/lib/fe6515707c62007e7715/m/3/b0c011a2-d468-414b-a8a2-8595b3ec7b34.jpg" alt="" border="0" align="absmiddle">
                                                                </td>
                                                        
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </a>
                                        <!--<![endif]-->
                              
                                     <!-- Deep link implementation END SFMC99726  -->

                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
    
            <!-- End CTA desktop-->


            <!-- CTA mobile-->
    
                <!--[if !mso]><!-->
                <table class="show-mobile" style="width:100%;background-color:#ffffff;" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                    <tr>
                        <td>
                          <!-- Deep link implementation Start SFMC99726  -->
                            <a name="--mobile-CTA" id="--mobile-CTA" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivYaLwIakf3C92Y75hs7XnML0TkAPaTJ5cPkyOYazYqOf8sYn-OjDWz-50xtR9oj8gNs_QOwcDqQ5VtcEm1nVx93_ukZOodbjJQAS_" target="_blank" _urltype="11" _label="CTA"  style="text-decoration-line:none;text-decoration:none;" >
                                <table class="show-mobile" style="display:none;margin-top:40px; border:#ffffff  0px solid;margin-left:12px;margin-right:12px;" width="" height="auto" cellspacing="0" cellpadding="0" bgcolor="#111111" align="left">
                                    <tr class="show-mobile" style="display:none;">
                                        <td style="padding: 14px 20px 14px 20px; margin: 0px 0px 40px 0px; width:590px;" align="left">
                                            <table style="width: 100%;" width="100%" cellspacing="0" cellpadding="0" border="0" align="left">
                                                <tr>
                                                    <td name="--mobile-text" id="--mobile-text" style="padding-right: 0px;font-size:14px; line-height: 22px; font-family: AdihausDIN,Noto Sans, sans-serif; font-weight: 700; color:#ffffff; text-align: left;  text-transform: uppercase; letter-spacing:2px;text-decoration-line:none;text-decoration:none;" valign="middle" align="left" dir="">
                                                        Shop heren 
                                                    </td>
                                            
                                                    <td style="font-size: 0px; mso-line-height-alt: 0;" valign="middle" align="right">
                                                        <img name="--mobile-arrowImage" id="--mobile-arrowImage" style="display: block;padding-left:15px;" src="http://image.link.adidas.com/lib/fe6515707c62007e7715/m/3/b0c011a2-d468-414b-a8a2-8595b3ec7b34.jpg" alt="" border="0" align="absmiddle">
                                                    </td>
                                            
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </a>
                   
                       <!-- Deep link implementation END SFMC99726  -->
                  
                        </td>
                    </tr>
                </table>
                <!--<![endif]-->
    
            <!-- END CTA mobile -->

        </td></tr></table>
                                                    </td>
                                                </tr>
                                        
                                        
                                        
                                                <tr align="center">
                                                    <td align="center" valign="center">
                                                        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">

        <!--        -->

            <!-- CTA desktop-->
    
                <table class="hideMobile" style="width:100%;max-width:640px;" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                    <tr>
                        <td>
                            <table class="hideMobile" style="width:100%; padding-top:16px;background-color:#ffffff" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                                <tr>
                                    <td>
                                      <!-- Deep link implementation Start SFMC99726  -->
                                      <!--[if mso]>                                 <table style="float:left;border-collapse: collapse; border-spacing: 0;" height="auto" cellspacing="0" cellpadding="0" border="0" bgcolor="#111111" align="left">                                   <tr>                                     <td style="border:#ffffff 0px solid; margin:0px 0px 40px 0px;" valign="middle" align="left">                                       <table cellspacing="0" cellpadding="0" border="0" style="mso-line-height-rule: exactly; line-height: 16px;" align="center">                                         <tr>                                           <td valign="middle" align="left" dir="" style="mso-padding-alt:14px   14px 20px; mso-line-height-rule: exactly; line-height: 16px;">                                             
        <a name="--desktop-CTA" id="desktop-CTA" href="https://www.adidas.nl/dames-black_friday" target="_blank" _urltype="11" _label="CTA" alias="CTA" mc-deep-link="true" dir="" style="display:block; mso-line-height-rule:exactly; line-height:16px; font-size:14px; font-family:AdihausDIN,Noto Sans, sans-serif; font-weight:700; color:#ffffff; text-align:left; text-transform:uppercase; letter-spacing:2px; text-decoration:none; mso-text-decoration:none; text-underline:none;"><span style="text-decoration-line:none; text-decoration:none; text-underline:none; color:#ffffff;">Shop dames</span></a>                                           </td>                                                                                      <td valign="middle" align="right" style="mso-padding-alt:14px 20px 14px 15px; font-size:0px; mso-line-height-alt:0; mso-line-height-rule: exactly; line-height: 16px;">                                             
        <a name="--desktop-CTA-arrow" id="desktop-CTA-arrow" href="https://www.adidas.nl/dames-black_friday" target="_blank" _urltype="11" _label="CTA" alias="CTA" mc-deep-link="true" style="display:block; font-size:0px; text-decoration:none; mso-text-decoration:none;"><img style="display:block;" src="http://image.link.adidas.com/lib/fe6515707c62007e7715/m/3/b0c011a2-d468-414b-a8a2-8595b3ec7b34.jpg" alt="" border="0" align="absmiddle"></a>                                           </td>                                                                                    </tr>                                       </table>                                     </td>                                   </tr>                                 </table>                                 <![endif]-->
                                        <!--[if !mso]><!-->
                                        <a name="--desktop-CTA" id="desktop-CTA" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivYj8Y0I9t6lT9HSXcenvkycD7b1hutovsvHO5ii8ZYNYwAq8RgbzX2Jm_vqzzYPwWpJnR7yV9I_HGvgwcQ5KVx57IgJi7w1W2GnO5" target="_blank" _urltype="11" _label="CTA"  style="text-decoration-line:none;text-decoration:none;" >
                                            <table class="hideMobile" style="float:left;border-collapse: collapse; border-spacing: 0;" height="auto" cellspacing="0" cellpadding="0" border="0" bgcolor="#111111" align="left">
                                                <tr class="hideMobile">
                                                    <td width="100%" style="border:#ffffff 0px solid; margin:0px 0px 40px 0px;width:100%;" align="left">
                                                        <table style="width: 100%; padding:14px 20px 14px 20px;mso-line-height-rule: exactly; line-height: 16px;" cellspacing="0" cellpadding="0" border="0" align="center">
                                                            <tr>
                                                                <td name="--desktop-text" id="--desktop-text" style="mso-line-height-rule: exactly; line-height: 16px;font-size:14px; font-family: AdihausDIN,Noto Sans, sans-serif; font-weight: 700; color:#ffffff; text-align: left; text-transform: uppercase; letter-spacing:2px;text-decoration-line:none;text-decoration:none;" valign="middle" align="left" dir="">
                                                                    Shop dames
                                                                </td>
                                                        
                                                                <td style="font-size: 0px; mso-line-height-alt: 0;padding-left:15px; text-decoration:none;mso-line-height-rule: exactly; line-height: 16px;" valign="middle" align="right">
                                                                    <img name="--desktop-arrowImage" id="--desktop-arrowImage" style="display: block;" src="http://image.link.adidas.com/lib/fe6515707c62007e7715/m/3/b0c011a2-d468-414b-a8a2-8595b3ec7b34.jpg" alt="" border="0" align="absmiddle">
                                                                </td>
                                                        
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </a>
                                        <!--<![endif]-->
                              
                                     <!-- Deep link implementation END SFMC99726  -->

                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
    
            <!-- End CTA desktop-->


            <!-- CTA mobile-->
    
                <!--[if !mso]><!-->
                <table class="show-mobile" style="width:100%;background-color:#ffffff;" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                    <tr>
                        <td>
                          <!-- Deep link implementation Start SFMC99726  -->
                            <a name="--mobile-CTA" id="--mobile-CTA" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivY5TwdIqQXscDxmT_caLZWArV9hhQCZPKhXE0PcaoMVUGzXqurPv27QwraPVO-iiS1BnhOmrfLV8XCpnFXdJ8P7ergsvRMLZt_QQs" target="_blank" _urltype="11" _label="CTA"  style="text-decoration-line:none;text-decoration:none;" >
                                <table class="show-mobile" style="display:none;margin-top:16px; border:#ffffff  0px solid;margin-left:12px;margin-right:12px;" width="" height="auto" cellspacing="0" cellpadding="0" bgcolor="#111111" align="left">
                                    <tr class="show-mobile" style="display:none;">
                                        <td style="padding: 14px 20px 14px 20px; margin: 0px 0px 40px 0px; width:590px;" align="left">
                                            <table style="width: 100%;" width="100%" cellspacing="0" cellpadding="0" border="0" align="left">
                                                <tr>
                                                    <td name="--mobile-text" id="--mobile-text" style="padding-right: 0px;font-size:14px; line-height: 22px; font-family: AdihausDIN,Noto Sans, sans-serif; font-weight: 700; color:#ffffff; text-align: left;  text-transform: uppercase; letter-spacing:2px;text-decoration-line:none;text-decoration:none;" valign="middle" align="left" dir="">
                                                        Shop dames 
                                                    </td>
                                            
                                                    <td style="font-size: 0px; mso-line-height-alt: 0;" valign="middle" align="right">
                                                        <img name="--mobile-arrowImage" id="--mobile-arrowImage" style="display: block;padding-left:15px;" src="http://image.link.adidas.com/lib/fe6515707c62007e7715/m/3/b0c011a2-d468-414b-a8a2-8595b3ec7b34.jpg" alt="" border="0" align="absmiddle">
                                                    </td>
                                            
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </a>
                   
                       <!-- Deep link implementation END SFMC99726  -->
                  
                        </td>
                    </tr>
                </table>
                <!--<![endif]-->
    
            <!-- END CTA mobile -->

        </td></tr></table>
                                                    </td>
                                                </tr>
                                        
                                       
                                        
                                                <tr align="center">
                                                    <td align="center" valign="center">
                                                        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">

        <!--        -->

            <!-- CTA desktop-->
    
                <table class="hideMobile" style="width:100%;max-width:640px;" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                    <tr>
                        <td>
                            <table class="hideMobile" style="width:100%; padding-top:16px;background-color:#ffffff" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                                <tr>
                                    <td>
                                      <!-- Deep link implementation Start SFMC99726  -->
                                      <!--[if mso]>                                 <table style="float:left;border-collapse: collapse; border-spacing: 0;" height="auto" cellspacing="0" cellpadding="0" border="0" bgcolor="#111111" align="left">                                   <tr>                                     <td style="border:#ffffff 0px solid; margin:0px 0px 40px 0px;" valign="middle" align="left">                                       <table cellspacing="0" cellpadding="0" border="0" style="mso-line-height-rule: exactly; line-height: 16px;" align="center">                                         <tr>                                           <td valign="middle" align="left" dir="" style="mso-padding-alt:14px   14px 20px; mso-line-height-rule: exactly; line-height: 16px;">                                             
        <a name="--desktop-CTA" id="desktop-CTA" href="https://www.adidas.nl/kinderen-black_friday" target="_blank" _urltype="11" _label="CTA" alias="CTA" mc-deep-link="true" dir="" style="display:block; mso-line-height-rule:exactly; line-height:16px; font-size:14px; font-family:AdihausDIN,Noto Sans, sans-serif; font-weight:700; color:#ffffff; text-align:left; text-transform:uppercase; letter-spacing:2px; text-decoration:none; mso-text-decoration:none; text-underline:none;"><span style="text-decoration-line:none; text-decoration:none; text-underline:none; color:#ffffff;">Shop kids</span></a>                                           </td>                                                                                      <td valign="middle" align="right" style="mso-padding-alt:14px 20px 14px 15px; font-size:0px; mso-line-height-alt:0; mso-line-height-rule: exactly; line-height: 16px;">                                             
        <a name="--desktop-CTA-arrow" id="desktop-CTA-arrow" href="https://www.adidas.nl/kinderen-black_friday" target="_blank" _urltype="11" _label="CTA" alias="CTA" mc-deep-link="true" style="display:block; font-size:0px; text-decoration:none; mso-text-decoration:none;"><img style="display:block;" src="http://image.link.adidas.com/lib/fe6515707c62007e7715/m/3/b0c011a2-d468-414b-a8a2-8595b3ec7b34.jpg" alt="" border="0" align="absmiddle"></a>                                           </td>                                                                                    </tr>                                       </table>                                     </td>                                   </tr>                                 </table>                                 <![endif]-->
                                        <!--[if !mso]><!-->
                                        <a name="--desktop-CTA" id="desktop-CTA" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivZONVc77PgFzObZNKq9xOTlwA6xveCyoxzY1ViPwuuURbI4HiurAzJN5dYCOlt1J697ev18V0rqN7SKP5mX4hcnZer1d45V3l7XER" target="_blank" _urltype="11" _label="CTA"  style="text-decoration-line:none;text-decoration:none;" >
                                            <table class="hideMobile" style="float:left;border-collapse: collapse; border-spacing: 0;" height="auto" cellspacing="0" cellpadding="0" border="0" bgcolor="#111111" align="left">
                                                <tr class="hideMobile">
                                                    <td width="100%" style="border:#ffffff 0px solid; margin:0px 0px 40px 0px;width:100%;" align="left">
                                                        <table style="width: 100%; padding:14px 20px 14px 20px;mso-line-height-rule: exactly; line-height: 16px;" cellspacing="0" cellpadding="0" border="0" align="center">
                                                            <tr>
                                                                <td name="--desktop-text" id="--desktop-text" style="mso-line-height-rule: exactly; line-height: 16px;font-size:14px; font-family: AdihausDIN,Noto Sans, sans-serif; font-weight: 700; color:#ffffff; text-align: left; text-transform: uppercase; letter-spacing:2px;text-decoration-line:none;text-decoration:none;" valign="middle" align="left" dir="">
                                                                    Shop kids
                                                                </td>
                                                        
                                                                <td style="font-size: 0px; mso-line-height-alt: 0;padding-left:15px; text-decoration:none;mso-line-height-rule: exactly; line-height: 16px;" valign="middle" align="right">
                                                                    <img name="--desktop-arrowImage" id="--desktop-arrowImage" style="display: block;" src="http://image.link.adidas.com/lib/fe6515707c62007e7715/m/3/b0c011a2-d468-414b-a8a2-8595b3ec7b34.jpg" alt="" border="0" align="absmiddle">
                                                                </td>
                                                        
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </a>
                                        <!--<![endif]-->
                              
                                     <!-- Deep link implementation END SFMC99726  -->

                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
    
            <!-- End CTA desktop-->


            <!-- CTA mobile-->
    
                <!--[if !mso]><!-->
                <table class="show-mobile" style="width:100%;background-color:#ffffff;" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                    <tr>
                        <td>
                          <!-- Deep link implementation Start SFMC99726  -->
                            <a name="--mobile-CTA" id="--mobile-CTA" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivZSX6ktjpttzC86xMEsW-ByZvgk1E2IYxhyPG_cp9Kkq7f2X9KeoW217JuDy4W_hFATXwwWu6UqVwoUIGJqYMNBWj4MHF6eIC1TWT" target="_blank" _urltype="11" _label="CTA"  style="text-decoration-line:none;text-decoration:none;" >
                                <table class="show-mobile" style="display:none;margin-top:16px; border:#ffffff  0px solid;margin-left:12px;margin-right:12px;" width="" height="auto" cellspacing="0" cellpadding="0" bgcolor="#111111" align="left">
                                    <tr class="show-mobile" style="display:none;">
                                        <td style="padding: 14px 20px 14px 20px; margin: 0px 0px 40px 0px; width:590px;" align="left">
                                            <table style="width: 100%;" width="100%" cellspacing="0" cellpadding="0" border="0" align="left">
                                                <tr>
                                                    <td name="--mobile-text" id="--mobile-text" style="padding-right: 0px;font-size:14px; line-height: 22px; font-family: AdihausDIN,Noto Sans, sans-serif; font-weight: 700; color:#ffffff; text-align: left;  text-transform: uppercase; letter-spacing:2px;text-decoration-line:none;text-decoration:none;" valign="middle" align="left" dir="">
                                                        Shop kids 
                                                    </td>
                                            
                                                    <td style="font-size: 0px; mso-line-height-alt: 0;" valign="middle" align="right">
                                                        <img name="--mobile-arrowImage" id="--mobile-arrowImage" style="display: block;padding-left:15px;" src="http://image.link.adidas.com/lib/fe6515707c62007e7715/m/3/b0c011a2-d468-414b-a8a2-8595b3ec7b34.jpg" alt="" border="0" align="absmiddle">
                                                    </td>
                                            
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </a>
                   
                       <!-- Deep link implementation END SFMC99726  -->
                  
                        </td>
                    </tr>
                </table>
                <!--<![endif]-->
    
            <!-- END CTA mobile -->

        </td></tr></table>
                                                    </td>
                                                </tr>
                                        
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table></td></tr></table>
 
        <!-- -->

        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!--       -->
          <!-- HeroImage desktop-->

    
        <table class="hideMobile" width="100%" height="auto" cellspacing="0" cellpadding="0" align="center">
                      <tr class="hideMobile">
                              <td style="width:100%;height:100%" width="100%" height="100%" align="center">
                <table class="hideMobile" width="100%" style="min-width:100%" cellspacing="0" cellpadding="0" border="0">
                               <tr class="hideMobile">
                                    <td>
                                        <table width="100%" style="height:auto;padding-top:40px;" cellspacing="0" cellpadding="0" border="0" align="center">
                                            <tr>
                                                <td valign="top" align="center" width="100%" height="100%" style="width:100%;height:100%;">
                                                  <!-- Deep link implementation Start SFMC99726  -->
                                           
                                                      <a class="--desktop-HeroImageLink" id="--desktop-HeroImageLink" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivZrRS4WizirkSlL_fNF0WP8uugZX_fsscTYBzJGJNBUai6_6fyo4flmVq8d184xXuoVPnXaKvT0pNu893OUCZApabCBlz6atrjzzQ" target="_blank" _urltype="11" _label=""  >
                                               
                                                        <img name="HeroImage" id="--desktop-HeroImage" style="display:block; max-width:100%; max-height:100%;" src="https://mi-eu.adidas.com/p/rp/105acdba914ba74a.png?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125&MI_COUNTRY=NL" alt="" border="0" align="absmiddle" max-width="100%" max-height="100%" width="640">
                                                     </a>
                                          
                                        <!-- Deep link implementation END SFMC99726  -->
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                 </table>
                        </td>
          </tr>

        </table>


            <!-- End HeroImage desktop-->

           <!-- HeroImage mobile-->
    
                <!--[if !mso]><!-->

                <table class="show-mobile" style="display:none;padding-top:40px;" width="100% !important" height="auto" cellspacing="0" cellpadding="0" border="0" align="">
                                <tr>
                                    <td width="480px">
                                        <table style="height:auto; margin-left: auto;                                 margin-right: auto; " cellspacing="0" cellpadding="0" border="0" align="center">
                                            <tr>                                       
                                                <td align="center">
                                                  <!-- Deep link implementation Start SFMC99726  -->
                                                    <a class="HeroImage-link" name="--mobile-HeroImage-Link" id="--mobile-HeroImage-Link" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivZ-KUFK3qye0_DREH3PJwKhSGBH9Nnf9u85lzFVAhGRWRrCTpujo_OHShTWJlVtkHyMaIPcdMpEJLAUsSONxUiWfxjVnNcJHGQB_i" target="_blank" _urltype="11" _label=""  >
                                                        <img name="HeroImage" id="--mobile-HeroImage" style="display: block;width:100%;margin-left: auto;                                                 margin-right: auto;" src="https://mi-eu.adidas.com/p/rp/c943073e7087e2de.png?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125&MI_COUNTRY=NL" alt="" border="0" align="center" class="resizeImg">
                                                     </a>      
                                          
                                   <!-- Deep link implementation END SFMC99726  -->
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                <!--<![endif]-->
    
            <!-- END HeroImage mobile -->
        </td></tr></table>
 
        <!-- -->

        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!--    -->

        <table class="test" width="100%" height="100%" border="0" cellspacing="0" cellpadding="0">
          <tr>
            <td align="center" valign="center" style="background-color:#ffffff;" bgcolor="#000000">
              <table width="100%" height="100%" border="0" cellspacing="0" cellpadding="0" align="center" valign="center">
                <tr>
                  <td align="center" valign="center" style="mso-padding-top-alt:0px;">
                    <table width="640" class="container" style="background-color:#ffffff;height:auto; padding-top:0px;" bgcolor="#ffffff" border="0" cellspacing="0" cellpadding="0" align="center" valign="center">
              
                      <tr align="center">
                
                        <td align="center" valign="top" style="mso-padding-alt: 0px 0 0 0;">
                          <!-- Deep link implementation Start SFMC99726  -->
                           <a style="display: block;" target="_blank" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivaKVJqisJwy-RpVFvbnTzCxeByZkTy0BydufG4CLW4F8beeT9g8UJIW622xS2sd2x1fiNn2SzbsyuonI3SXIih5jbP-TEC0H-uAu0"  _urltype="11"  alt="Product Grid Headline">   
                          <img alt="" style="border: 0; display: block;max-width:640px" width="100%" max-width="640" border="0" class="adi-container" src="https://mi-eu.adidas.com/p/rp/7f86132300a9331a.png?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125&mi_country=NL" >   </a> 
                  
                          <!-- Deep link implementation END SFMC99726  -->
                        </td>
                
                
                
                      </tr>
              
                    </table>
                  </td>
                </tr>
              </table> 
            </td>
          </tr>
        </table> 
 

        <!-- Tracking pixel -->
        <table width="1" height="1" cellpadding="0" cellspacing="0" border="0"> <tr> <td style="font-size:0px; line-height:0px;"> <img src="https://mi.adidas.com/p/up/b7ca433f5d84cc1a/o.gif?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125" width="1" height="1" alt="" aria-hidden="true"> </td> </tr></table>
        </td></tr></table>
 
        <!-- -->

        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!--    -->

        <table class="test" width="100%" height="100%" border="0" cellspacing="0" cellpadding="0">
          <tr>
            <td align="center" valign="center" style="background-color:#ffffff;" bgcolor="#000000">
              <table width="100%" height="100%" border="0" cellspacing="0" cellpadding="0" align="center" valign="center">
                <tr>
                  <td align="center" valign="center" style="mso-padding-top-alt:0px;">
                    <table width="640" class="container" style="background-color:#ffffff;height:auto; padding-top:0px;" bgcolor="#ffffff" border="0" cellspacing="0" cellpadding="0" align="center" valign="center">
              
                      <tr align="center">
                
                        <td align="center" valign="top" style="mso-padding-alt: 0px 0 0 0;">
                          <!-- Deep link implementation Start SFMC99726  -->
                           <a style="display: block;" target="_blank" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivaUeXJT8HGndyeX72W7Aui_G0YivQBOHddJNAXoJNnib5HbJ5HQTIjVNtJ-0mJoQLPIDed4ZmeAQLnf4QiZSujA40uYgayaUQa7lZ"  _urltype="11"  alt="Display images to show real-time content">   
                          <img alt="" style="border: 0; display: block;width:100%;max-width:306px" width="100%" max-width="306" border="0" class="adi-container" src="https://mi-eu.adidas.com/p/rp/8837cf4475fd9182.png?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125&P_POS_CLS_ORG_PCT=53.000000000000000&P_POS_CLS_RUN_PCT=&mi_country=NL&P_POS_CLS_TRN_PCT=&P_POS_CLS_FOO_PCT=63.000000000000000&mi_genderGene=Male"  >   </a> 
                  
                          <!-- Deep link implementation END SFMC99726 -->
                        </td>
                  
                        <td valign="top" width="28" height="30" style="font-weight:normal; padding:0; vertical-align: top; font-size: 30px; line-height:30px; width:28px; height:30px;"> &nbsp; </td> 
                
                
                        <td align="center" valign="top" style="mso-padding-alt: 0px 0 0 0;">
                          <!-- Deep link implementation Start SFMC99726  -->
                           <a style="display: block;" target="_blank" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivamveXiJM7bHeIvANQUc7e825qV1daEJuyNXFfN22fJWK3AKjzgZViwaHaOmHVxfpj8YXaLqHYnqVyNSblTXMI4RXEZSgR0pWzQbJ"  _urltype="11"  alt="Display images to show real-time content">   
                          <img alt="" style="border: 0; display: block;max-width:306px" width="100%" max-width="306" border="0" class="adi-container" src="https://mi-eu.adidas.com/p/rp/b2301375c85637ce.png?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125&P_POS_CLS_ORG_PCT=53.000000000000000&P_POS_CLS_RUN_PCT=&mi_country=NL&P_POS_CLS_TRN_PCT=&P_POS_CLS_FOO_PCT=63.000000000000000&mi_genderGene=Male"  >   </a> 
                  
                          <!-- Deep link implementation END SFMC99726  -->
                        </td>
                 
                
                
                      </tr>
              
                    </table>
                  </td>
                </tr>
              </table> 
            </td>
          </tr>
        </table> 
 

        <!-- Tracking pixel -->
        <table width="1" height="1" cellpadding="0" cellspacing="0" border="0"> <tr> <td style="font-size:0px; line-height:0px;"> <img src="https://mi.adidas.com/p/up/b7ca433f5d84cc1a/o.gif?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125" width="1" height="1" alt="" aria-hidden="true"> </td> </tr></table>
        </td></tr></table>
 
        <!-- -->

        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">

  
        <!-- Space desktop-->
        <table class="hideMobile" border="0" width="100%" height="auto" cellspacing="0" cellpadding="0">
          <tr>
             <td style="width:100%;" width="100%" align="center"> 
                <table border="0" width="640" height="auto" cellspacing="0" cellpadding="0" style="background-color:#ffffff;padding-top: 40px;max-width:640px!important;" bgcolor="#ffffff">
                    <tr>
                        <td></td>
                    </tr>
               </table>
            </td>
          </tr>
        </table>
         <!-- End Space desktop-->


        <!-- Space mobile-->
         <!--[if !mso]><!-->
        <table class="show-mobile" border="0" width="100%" height="auto" cellspacing="0" cellpadding="0" style="display:none;background-color:#ffffff;">
            <tr>
                <td style="width:100%;" width="100%" align="center"> 
                    <table border="0" width="100%" height="auto" cellspacing="0" cellpadding="0" style="background-color:#ffffff;padding-top: 40px;max-width:640px;" bgcolor="#ffffff">
                        <tr>
                            <td></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <!--<![endif]-->
            <!-- END Space mobile -->
        </td></tr></table>
 
        <!-- -->

        <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!--    -->

        <table class="test" width="100%" height="100%" border="0" cellspacing="0" cellpadding="0">
          <tr>
            <td align="center" valign="center" style="background-color:#ffffff;" bgcolor="#000000">
              <table width="100%" height="100%" border="0" cellspacing="0" cellpadding="0" align="center" valign="center">
                <tr>
                  <td align="center" valign="center" style="mso-padding-top-alt:0px;">
                    <table width="640" class="container" style="background-color:#ffffff;height:auto; padding-top:0px;" bgcolor="#ffffff" border="0" cellspacing="0" cellpadding="0" align="center" valign="center">
              
                      <tr align="center">
                
                        <td align="center" valign="top" style="mso-padding-alt: 0px 0 0 0;">
                          <!-- Deep link implementation Start SFMC99726  -->
                           <a style="display: block;" target="_blank" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCiva0D_8w5qWUKJvNhZC1sYmkgLZYq23YEdD5qdptowcd3J8cmZTUjHDfgYb3L4LUaeVfBHqk2uHhyuV0WWdc5cSVCqG8N0nYEX4kk5"  _urltype="11"  alt="Display images to show real-time content">   
                          <img alt="" style="border: 0; display: block;width:100%;max-width:306px" width="100%" max-width="306" border="0" class="adi-container" src="https://mi-eu.adidas.com/p/rp/1d1d1ec950b4e409.png?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125&P_POS_CLS_ORG_PCT=53.000000000000000&P_POS_CLS_RUN_PCT=&mi_country=NL&P_POS_CLS_TRN_PCT=&P_POS_CLS_FOO_PCT=63.000000000000000&mi_genderGene=Male"  >   </a> 
                  
                          <!-- Deep link implementation END SFMC99726 -->
                        </td>
                  
                        <td valign="top" width="28" height="30" style="font-weight:normal; padding:0; vertical-align: top; font-size: 30px; line-height:30px; width:28px; height:30px;"> &nbsp; </td> 
                
                
                        <td align="center" valign="top" style="mso-padding-alt: 0px 0 0 0;">
                          <!-- Deep link implementation Start SFMC99726  -->
                           <a style="display: block;" target="_blank" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivbNfzzelIr7Q323UBpDNo2PwKfoCKgzCYG-7elIy9eaMLqzu-sXIqOJAJ8oZ3ViTUUHUwMDL8c0__IkgamhzmMITC-yXUVGJpQBjv"  _urltype="11"  alt="Display images to show real-time content">   
                          <img alt="" style="border: 0; display: block;max-width:306px" width="100%" max-width="306" border="0" class="adi-container" src="https://mi-eu.adidas.com/p/rp/680fc6e63093bc79.png?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125&P_POS_CLS_ORG_PCT=53.000000000000000&P_POS_CLS_RUN_PCT=&mi_country=NL&P_POS_CLS_TRN_PCT=&P_POS_CLS_FOO_PCT=63.000000000000000&mi_genderGene=Male"  >   </a> 
                  
                          <!-- Deep link implementation END SFMC99726  -->
                        </td>
                 
                
                
                      </tr>
              
                    </table>
                  </td>
                </tr>
              </table> 
            </td>
          </tr>
        </table> 
 

        <!-- Tracking pixel -->
        <table width="1" height="1" cellpadding="0" cellspacing="0" border="0"> <tr> <td style="font-size:0px; line-height:0px;"> <img src="https://mi.adidas.com/p/up/b7ca433f5d84cc1a/o.gif?mi_u=42UZ9VDSNIZXBHZ5&mi_ecmp=4468125" width="1" height="1" alt="" aria-hidden="true"> </td> </tr></table>
        </td></tr></table>
 
        <!--  --></td></tr></table>
                </td>
              </tr>
              <tr>
                <td align="center" valign="top" >
                  <table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner"><!--  -->

        <!--  -->
        <!-- Footer Strapline starts here! -->
        <table class="hideMobile" width="100%" height="100%" border="0" cellspacing="0" cellpadding="0">
            <tr class="hideMobile">
                <td align="center" valign="top" style="                 background-color: #ffffff;                 padding-top: 45px;                 padding-bottom: 5px;             " bgcolor="#ffffff">
                    <table width="640" class="container" style="background-color: #ffffff" bgcolor="#ffffff" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="left" valign="top" style="padding-left: 20px; padding-right: 20px">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0" style="                                 border-top: 1px solid #c6c6c6;                                 mso-border-bottom-alt: 1px solid #c6c6c6;                             ">
                                    <tr>
                                        <td style="                                         align: center;                                         text-align: center;                                         mso-line-height-rule: exactly;                                         padding: 15px 0px 15px 0px;                                         border-bottom: 1px solid #c6c6c6;                                     " width="592px">
                                    
        <a href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivbcHS0VywEP8PKnqY6SsRriSv9go0Ds0UjtgRivpRhW2dkFQOI4xmSS_edXX9dtPI_ff1VC9BOvuStItKWeFpaciuzGC1EDKgQRQE" id="footer-app-promotion-link"  name="footer-app-promotion-link" style="                                             color: #111111;                                             mso-line-height-rule: exactly;                                             text-decoration: none;                                             font-weight: 700;                                             font-size: 14px;                                             line-height: 22px;                                             text-transform: uppercase;                                             letter-spacing: 2px;                                         
            font-family: AdihausDIN, Noto Sans,                                                 sans-serif;                                         ">
                                                adidas levert al sinds 1949 de beste samenwerkingen, stijlen en sportkleding
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <!--[if !mso]><!-->
        <table class="show-mobile" style="display: none" width="100%" height="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td align="center" valign="center" style="                 background-color: #ffffff;                 padding-top: 45px;                 padding-bottom: 5px;             " bgcolor="#ffffff">
                    <table width="640" class="container" style="background-color: #ffffff" bgcolor="#ffffff" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="center" valign="center" style="padding-left: 20px; padding-right: 20px">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0" style="                                 border-top: 1px solid #c6c6c6;                                 border-bottom: 1px solid #c6c6c6;                                 padding: 15px 0px 15px 0px;                             ">
                                    <tr>
                                        <td align="center" valign="center" style="                                         font-size: 14px;                                         font-family: AdiHausDIN;                                         font-weight: 700;                                         mso-line-height-rule: exactly;                                         color: #111111;                                     " height="44px">
                                    
        <a href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivbkqNmV0nQ_yYL4bkOyBKm3OP6xSkErHXhJdzIO8jq4KdYkX9HHE0raqaI_Pd-LsvAcYbbrIJEB4f9fZYMCqSNJIJe7wRbbQJoLpi" id="footer-app-promotion-link"  name="footer-app-promotion-link" style="                                             color: #111111;                                             mso-line-height-rule: exactly;                                             text-decoration: none;                                             font-weight: 700;                                             font-size: 14px;                                             line-height: 22px;                                             font-family: AdihausDIN, Noto Sans,                                                 sans-serif;                                     
                text-transform: uppercase;                                             letter-spacing: 2px;                                         ">
                                                adidas levert al sinds 1949 de beste samenwerkingen, stijlen en sportkleding
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <!--<![endif]-->
        <!-- Footer Strapline ends here! -->
        <!--      --></td></tr></table><table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner"><!--  -->

        <!---->
        <table width="100%" height="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td align="center" valign="top" bgcolor="#ffffff">
                    <table border="0" width="640" cellpadding="0" cellspacing="0" class="container">
                        <tr>
                            <td align="left" valign="top" class="mobile-footer-padding-privacy-block" style="padding:40px 20px;">
                                <table border="0" cellpadding="0" cellspacing="0" width="auto">
                                    <tr>
                                        <!---->
                                        <th align="left" valign="top" style="font-weight:normal; margin:0; vertical-align:top;" class="mobile-privacy-transactional desktop-nowrap-property">
                                            <table border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td name="footer-my-account-text" id="footer-my-account-text" align="left" valign="top" style="font-family:AdihausDIN, Noto Sans, sans-serif; font-size:14px;Line-height: 22px; padding-right:15px;">
                                                        <a name="footer-my-account-link" id="footer-my-account-link" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivb5vp20Ko-JgnWr9FMSGvMpPlSZ1GId351aDvu-VThiwqOW7r1rbXoT5yqzCfHQkIIvNRBnq-XzUCXItW7LLxyNs9I8K2eBlGJ2k3" _label="FooterAdidas0" target="_blank"  style="color:#000000;text-decoration:none;">
                                                        Mijn account
                                                        </a>
                                                    </td>
                                                </tr>
                                            </table>
                                        </th>
                                        <!---->

                                        <!---->
                                        <th align="left" valign="top" style="font-weight:normal; margin:0; vertical-align:top;" class="mobile-privacy-transactional desktop-nowrap-property">
                                            <table border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td name="footer-privacy-statement-text" id="footer-privacy-statement-text" align="left" valign="top" style="font-family:AdihausDIN, Noto Sans, sans-serif; font-size:14px;Line-height: 22px; padding-right:15px;">
                                                        <a name="footer-privacy-statement-link" id="footer-privacy-statement-link" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivcGWOmZkt1CV-pOQoMTM06IZB7Mp4xd7scieyZdk-gVunl2msifQz5peNH_ax3bdPf9JCcTdxb589musXlVaQfSicqWHlScZOmH19" _label="FooterPrivacyPolicy0"  target="_blank" style="color:#000000;text-decoration:none;">
                                                        Privacyverklaring
                                                        </a>
                                                    </td>
                                                </tr>
                                            </table>
                                        </th>
                                        <!---->

                                        <!---->
                                        <th align="left" valign="top" style="font-weight:normal; margin:0; vertical-align:top;" class="mobile-privacy-transactional desktop-nowrap-property">
                                            <table border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td name="footer-support-text" id="footer-support-text" align="left" valign="top" style="font-family:AdihausDIN, Noto Sans, sans-serif; font-size:14px;Line-height: 22px; padding-right:15px; white-space: nowrap;">
                                                        <a name="footer-support-link" id="footer-support-link" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivcTjZy1-7DdKIiqJHGvOC60GuOOq8WClTaRTAWD1bc5qpeZjm_2DfHQhWAVhizAVW_4lEMJbInUxBhU5egIaMSmOJ4XheHozfeJhp" _label="FooterHelp0"  target="_blank" style="color:#000000;text-decoration:none;">
                                                        Support
                                                        </a>
                                                    </td>
                                                </tr>
                                            </table>
                                        </th>
                                        <!---->

                                        <!---->

                                        <!----> 
                                        <th align="left" valign="top" style="font-weight:normal; margin:0; vertical-align:top;" class="mobile-privacy-transactional desktop-nowrap-property">
                                            <table border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td name="footer-unsubscribe-text" id="footer-unsubscribe-text" align="left" valign="top" style="font-family:AdihausDIN, Noto Sans, sans-serif; font-size:14px;Line-height: 22px; padding-right:15px; white-space: nowrap;">
                                                    <!--                                                                                              -->
                                                        <a name="footer-unsubscribe-link" id="footer-unsubscribe-link" style="color:#000000;text-decoration:none;" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivcg4MjvbG008r_LRbq63G2qIp7fVYqpAg3Y217gwsWboOUzeevk3L0ozgXikUIFPf5b8lwL02c5lBTANOjYRX3xVb4oLSRze4UwjW" _label="FooterUnsubscribe0"  _type="optout" target="_blank">Afmelden
                                                        </a>
                                                    </td>
                                                </tr>
                                            </table>
                                        </th>
                                        <!---->

                                        <!---->
                                        <!-- solution for long footer link texts - moving to two lines if the character count crosses 81 limit-->
                                        <!-- 81 Character is the limit where we can add text with out breaking the alignment--> 
                                        <!---->

                                        <!---->
                                        <th align="left" valign="top" style="font-weight:normal; margin:0; vertical-align:top;" class="mobile-privacy-transactional desktop-nowrap-property">
                                            <table border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td name="footer-adidas-website-text" id="footer-adidas-website-text" align="left" valign="top" style="font-family:AdihausDIN, Noto Sans, sans-serif; font-size:14px;Line-height: 22px; padding-right:15px; white-space: nowrap;">
                                                        <a name="footer-adidas-website-link" id="footer-adidas-website-link" href="https://click.link.adidas.com/?qs=ABp7ImQiOjUwNjMsInQiOjEzMjI5LCJzIjoxfQABAAAAAAKuQCivc9gXPs0oM6tJhIV2_h7-d01jAL1qjyg84XyY5IYlnk5iWXwHkK3YVD6sWvKWMqDhQ5S-7pmb8D-viyN-AzdyuIj1bcUknHuBrqco" _label="FooterAdidas0"  target="_blank" style="color:#000000;text-decoration:none;">
                                                        adidas.nl
                                                        </a>
                                                    </td>
                                                </tr>
                                            </table>
                                        </th>
                                        <!---->

                                        <!---->
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>

        <!----></td></tr></table><table cellpadding="0" cellspacing="0" width="100%" role="presentation" style="min-width: 100%; " class="stylingblock-content-wrapper"><tr><td class="stylingblock-content-wrapper camarker-inner">
        <!---->

        <table width="100%" height="100%" border="0" cellspacing="0" cellpadding="0"> 
            <tr>
                <td style="padding:0px 0px 0px 0px;">
                    <table width="100%" height="100%" border="0" cellspacing="0" cellpadding="0">
                 
                        <!---->

                        <!---->
                        <tr>
                            <td align="center" valign="top" bgcolor="#ffffff">
                                <table border="0" width="640" cellpadding="0" cellspacing="0" class="container" style="background-color:#ffffff;" bgcolor="#ffffff">
                                    <tr>
                                        <td align="left" valign="top" class="mobile-padding-20" style="padding:0px 20px 0px 20px;">
                                            <table border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td dir="" align="left" id="footer-disclaimer-menu-address-text" name="footer-disclaimer-menu-address-text" valign="top" style="font-family:AdihausDIN, Noto Sans, sans-serif; font-size:14px; line-height:22px; color:#000000;">               
                                                        <a style="text-decoration:none; color:black;">© 2026 De verwerkingsverantwoordelijken van adidas: adidas AG</a>              
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <!---->

                    </table>
                </td>
            </tr>
        </table>




        </td></tr></table>
              </tr>
              <!-- ************************ END RENDER FOOTER ************************** -->
            </table>
          </body>
        </html>
        """;
}
