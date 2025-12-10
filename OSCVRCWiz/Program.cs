using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Speech.Synthesis;

namespace OSCVRCWiz
{
    internal static class Program
    {

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        /// 
        [STAThread]

        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            try
            {
                ApplicationConfiguration.Initialize();
            }
            catch (Exception ex)
            {
                var errorMsg = ex.Message + "\n" + ex.TargetSite + "\n\nStack Trace:\n" + ex.StackTrace;
                try
                {
                    errorMsg += "\n\n" + ex.InnerException.Message + "\n" + ex.InnerException.TargetSite + "\n\nStack Trace:\n" + ex.InnerException.StackTrace;

                }
                catch { }

                try
                {
                    string basePath = AppDomain.CurrentDomain.BaseDirectory;
                    string relativePath = "Assets/CrashDump/CrashReport" + DateTime.Now.ToString("-MM-dd_h-mm-ss") + ".txt";
                    string FullFilePath = Path.Combine(basePath, relativePath);

                    File.WriteAllTextAsync(FullFilePath, errorMsg);

                }
                catch (Exception exx)
                {
                    MessageBox.Show("[Error Writing to Crash File: " + exx.Message + ". Crash file could not be accessed try moving tts voice wizard folder to a different location.]");
                }
                MessageBox.Show("A configuration initalization error occurred. Please join the discord and put a copy of the latest CrashReport.txt (located in the CrashDump folder) in #tts-voice-wizard-bugs with a explaination of what you were doing when it crashed");

            }

            // If invoked with --ssml-demo, run a simple SSML demo and exit.
            try
            {
                if (args != null && args.Length > 0)
                {
                    // support: --ssml-demo [--ssml-save <path>]
                    if (args.Contains("--ssml-demo"))
                    {
                        string? savePath = null;
                        for (int i = 0; i < args.Length; i++)
                        {
                            if (args[i].Equals("--ssml-save", StringComparison.OrdinalIgnoreCase))
                            {
                                // next arg is path if present
                                if (i + 1 < args.Length && !args[i + 1].StartsWith("--"))
                                {
                                    savePath = args[i + 1];
                                }
                            }
                            else if (args[i].StartsWith("--ssml-save=", StringComparison.OrdinalIgnoreCase))
                            {
                                savePath = args[i].Substring("--ssml-save=".Length).Trim('"');
                            }
                        }

                        RunSsmlDemo(savePath);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SSML demo failed: " + ex.Message);
                return;
            }

            try
            {
                Application.Run(new VoiceWizardWindow());
            }
            catch (Exception ex)
            {
               var errorMsg =  ex.Message + "\n"+ ex.TargetSite+ "\n\nStack Trace:\n" + ex.StackTrace;

                try 
                { 
                    errorMsg += "\n\n" + ex.InnerException.Message + "\n" + ex.InnerException.TargetSite + "\n\nStack Trace:\n" + ex.InnerException.StackTrace;
                
                }
                catch { }
               

               try
                {
                    string basePath = AppDomain.CurrentDomain.BaseDirectory;
                    string relativePath = "Assets/CrashDump/CrashReport" + DateTime.Now.ToString("-MM-dd_h-mm-ss") + ".txt";
                    string FullFilePath = Path.Combine(basePath, relativePath);

                    File.WriteAllTextAsync(FullFilePath, errorMsg);

                }
                catch (Exception exx)
                {
                    MessageBox.Show("[Error Writing to Crash File: " + exx.Message + ". Crash file could not be created try moving tts voice wizard folder to a different location.]");
                }
                MessageBox.Show("A application error occurred. Please join the discord and put a copy of the latest CrashReport.txt (located in the CrashDump folder) in #tts-voice-wizard-bugs with a explaination of what you were doing when it crashed");

                

            } 

          
               

        }

                private static void RunSsmlDemo(string? outputWavPath = null)
                {
                    using (var synth = new SpeechSynthesizer())
                    {
                        // Choose a voice if available (fallback to default)
                        try
                        {
                            var voice = synth.GetInstalledVoices().FirstOrDefault()?.VoiceInfo?.Name;
                            if (!string.IsNullOrEmpty(voice)) synth.SelectVoice(voice);
                        }
                        catch { }

                        // Short SSML sample demonstrating pitch and rate
                        var ssml = @"<speak version='1.0' xml:lang='en-US'>
          <voice>
            <prosody pitch='+10%' rate='-5%'>Hello — this is an SSML demo from TTS Voice Wizard.</prosody>
            <break time='400ms'/>
            <prosody pitch='-10%' rate='+10%'>It demonstrates pitch and speed changes using System.Speech.</prosody>
          </voice>
        </speak>";

                        Console.WriteLine("Starting SSML demo...");

                        // If an output path was provided, attempt to save to WAV as well
                        if (!string.IsNullOrWhiteSpace(outputWavPath))
                        {
                            try
                            {
                                var dir = Path.GetDirectoryName(outputWavPath);
                                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                                synth.SetOutputToWaveFile(outputWavPath);
                                synth.SpeakSsml(ssml);
                                synth.SetOutputToDefaultAudioDevice();

                                Console.WriteLine($"SSML demo saved to: {outputWavPath}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Failed to save SSML to WAV: " + ex.Message);
                            }
                        }

                        // Speak to default audio device as well (if saving, we already spoke to file)
                        try
                        {
                            synth.SetOutputToDefaultAudioDevice();
                            synth.SpeakSsml(ssml);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Failed to speak SSML: " + ex.Message);
                        }

                        Console.WriteLine("SSML demo finished.");
                    }
                }
    }
}