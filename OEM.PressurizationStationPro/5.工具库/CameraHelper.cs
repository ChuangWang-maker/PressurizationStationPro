using AForge.Controls;
using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OEM.PressurizationStationPro
{
    public class CameraHelper
    {
        private Timer timer;
        // 摄像头连接“预期”状态
        private bool wantCamRunning;
        // 设备源，用来操作摄像头
        private VideoCaptureDevice videoCapture;
        // 摄像头设备集合
        private FilterInfoCollection infoCollection;

        public int CameraIndex { get; set; }
        public VideoSourcePlayer VideoSourcePlayer { get; set; }

        public CameraHelper(int cameraIndex, VideoSourcePlayer videoSourcePlayer)
        {
            this.CameraIndex = cameraIndex;
            this.VideoSourcePlayer = videoSourcePlayer;

            timer = new Timer();
            timer.Interval = 3000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (wantCamRunning && (videoCapture == null || !videoCapture.IsRunning))
            {
                StartCamera();
            }
        }

        public FilterInfoCollection GetCameraList()
        {
            return new FilterInfoCollection(FilterCategory.VideoInputDevice);
        }

        public void StartCamera()
        {
            try
            {
                this.infoCollection = GetCameraList();
            }
            catch (Exception ex)
            {
                throw new Exception($"设备获取失败:{ex.Message}");
            }

            //已有连接的摄像头时先关闭
            if (videoCapture != null)
            {
                StopCamera();
            }

            if (infoCollection.Count > this.CameraIndex && this.CameraIndex >= 0)
            {
                videoCapture = new VideoCaptureDevice(infoCollection[this.CameraIndex].MonikerString);
                //启动摄像头
                this.VideoSourcePlayer.VideoSource = videoCapture;
                this.VideoSourcePlayer.Start();
            }
            wantCamRunning = true;
        }

        /// <summary>
        /// 关闭摄像头
        /// </summary>
        public void StopCamera()
        {
            if (this.VideoSourcePlayer.VideoSource != null)
            {
                //也可以用 Stop() 方法关闭
                //指示灯停止且等待
                this.VideoSourcePlayer.SignalToStop();
                //停止且等待
                this.VideoSourcePlayer.WaitForStop();
                this.VideoSourcePlayer.VideoSource = null;
            }
            wantCamRunning = false;
        }
    }
}
