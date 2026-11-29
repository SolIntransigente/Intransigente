using System.Diagnostics;
using Dazed.Vitals.Enforcer;

namespace Dazed.Vitals.VideoPlay
{
    internal class VideoAudio
    {
        private ContractHolder m_contractHolder;
        private bool m_disposed;
        private readonly Process m_audioProcess;
        public VideoAudio(string videoPath)
        {
            m_audioProcess = new();
            m_audioProcess.StartInfo.CreateNoWindow = true;
            m_audioProcess.StartInfo.FileName = PathUtils.BaseDirectoryCombine("ffmpeg\\ffplay.exe");
            m_audioProcess.StartInfo.Arguments = $"{PathUtils.BaseDirectoryCombine(videoPath)} -nodisp -autoexit";
            
            m_contractHolder = new([new(Dispose, ContractInfo.QuitInfo)]);
            // Phone.SubscribeToApplicationQuit(Dispose);
        }

        ~VideoAudio()
        {
            Dispose();
        }

        internal void Start()
        {
            m_audioProcess.Start();
        }

        internal void Dispose()
        {
            if (m_disposed)
                return;
            m_disposed = true;
            m_contractHolder.Dispose();
            m_audioProcess.Kill();
        }
    }
}
