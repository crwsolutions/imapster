using CommunityToolkit.Maui.Storage;
using Imapster.Popups;
using Imapster.Repositories;
using Imapster.Services;
using Microsoft.Extensions.AI;
#if DEBUG
using Microsoft.Maui.DevFlow.Agent;
#endif
using OpenAI;
using SkiaSharp.Views.Maui.Controls.Hosting;
using System.ClientModel;
using System.Text;

namespace Imapster
{
    public static class MauiProgram
    {
        private static async Task CleanupTempDirectoryAsync()
        {
            try
            {
                var tempDir = Path.Combine(FileSystem.AppDataDirectory, "temp");
                if (Directory.Exists(tempDir))
                {
                    foreach (var file in Directory.GetFiles(tempDir))
                    {
                        try { File.Delete(file); } catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                // Fire and forget - don't crash the app on cleanup failure
                Debug.WriteLine($"Failed to cleanup temp directory: {ex.Message}");
            }
        }

        public static MauiApp CreateMauiApp()
        {
            // MailKit decodes MIME bodies through System.Text.Encoding. Register the code pages
            // provider so legacy charsets (e.g. iso-2022-cn) resolve instead of throwing
            // ArgumentException during sync.
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            //var endpoint = "http://localhost:11434/";
            var endpoint = "http://localhost:8080/v1/";
            var modelId = "dummy";

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("FontAwesome6FreeSolid.otf", "FontAwesomeSolid");
                    fonts.AddFont("Inter.ttf", "Inter");
                })
                .AddViews()
                //.Services.AddChatClient(ChatClientBuilderChatClientExtensions.AsBuilder(new OllamaApiClient(endpoint, modelId))
                //    .UseFunctionInvocation()
                //    .Build());
                .Services.AddChatClient(new OpenAIClient(
                    new ApiKeyCredential("dummy"), // llama.cpp requires one, value ignored
                    new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
                    .GetChatClient(modelId)
                    .AsIChatClient()
                    .AsBuilder()
                    .UseFunctionInvocation()
                    .Build());

#if DEBUG
            builder.Logging.AddDebug();
            builder.AddMauiDevFlowAgent();
#endif
            //Window
            builder.Services.AddSingleton<AppWindow>();
            builder.Services.AddSingleton<AppShell>();

            // Register repositories
            builder.Services.AddSingleton<IFolderRepository, FolderRepository>();
            builder.Services.AddSingleton<IEmailRepository, EmailRepository>();
            builder.Services.AddSingleton<IAccountRepository, AccountRepository>();
            builder.Services.AddSingleton<IPromptRepository, PromptRepository>();

            // Register services
            builder.Services.AddSingleton<IImapSyncService, ImapSyncService>();
            builder.Services.AddSingleton<IAttachmentService, AttachmentService>();
            builder.Services.AddSingleton<IEmailImageService, EmailImageService>();

            builder.Services.AddSingleton(FolderPicker.Default);

            builder.Services.AddTransientPopup<PromptEditorPopup, PromptEditorPopupViewModel>();
            builder.Services.AddTransientPopup<MoveFolderPopup, MoveFolderPopupViewModel>();
            builder.Services.AddTransientPopup<AddAccountPopup, AccountEditorViewModel>();
            builder.Services.AddTransientPopup<EditAccountPopup, AccountEditorViewModel>();
            builder.Services.AddTransientPopup<CancelAiPopup, CancelAiViewModel>();
            builder.Services.AddTransientPopup<EmailFilterPopup, EmailFilterPopupViewModel>();
            builder.Services.AddTransientPopup<EmailSortPopup, EmailSortPopupViewModel>();

            var app = builder.Build();

#if DEBUG
            // Route the HtmlViewer's phase-timing lines into the load-trace log file.
            global::Imapster.HtmlViewer.Rendering.HtmlViewer.Trace = Diagnostics.LoadTrace.Log;
#endif

            Database.Initialize();
            _ = CleanupTempDirectoryAsync();
            return app;
        }
    }
}
