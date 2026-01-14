using C_sawapan_media;
using Grasshopper2.Components;
using Grasshopper2.Interop;
using Grasshopper2.Parameters;
using Grasshopper2.UI;
using GrasshopperIO;
using NAudio;
using NAudio.Wave;
using Rhino.Geometry;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;a
using System.Threading;
using System.Timers;
//本次程序引用至NAudio，作为声音可视线化的轮子
namespace view
{
    [IoId("9779806f-76fb-41c9-bb82-64d035b11f96")]
    public sealed class viewComponent : Component
    {
        private AudioMonitor monitor = new AudioMonitor();
        private System.Timers.Timer timer;
        private float currentVolume = 0.0f;
        private bool isRunning = false;
       
             
        public viewComponent() : base(new Nomen(
            "声音监听输入",
            "Description",
            "view",
            "Section"))
        {

            //timer = new System.Timers.Timer(10); // 每 100ms 更新一次
           // timer.Elapsed += (s, e) => Document?.Solution.DelayedExpire(this);
            //timer.Start();
        }

        public viewComponent(IReader reader) : base(reader) { }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void AddInputs(InputAdder inputs)
        {
            inputs.AddGeneric("Input1", "迭代","",Access.Item).Set(0);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        ///   private bool initialized = false;
        ///   
       
        protected override void AddOutputs(OutputAdder outputs)
        {
            outputs.AddGeneric("", "系统声音", "",Access.Twig);
        }
        //public override GH_Exposure Exposure => (GH_Exposure)2;

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="access">The IDataAccess object can be used to retrieve data from input parameters and 
        /// to store data in output parameters.</param>
        /// 
        //  private AudioMonitor monitor = new AudioMonitor();
        // private bool isRunning = false;
        private Stopwatch stopwatch;
        int t=0;
        List<double> ds = new List<double>();
        protected override void Process(IDataAccess access)
        {
            if(t==0)
            {
                monitor.Start();
                isRunning = true;
            }
            t++;
            bool enable = true;
            double outa= 0;
             if(enable)
            {
               
              
                
                float rms = monitor.GetRMS();
                outa = rms;
               

            }
            ds.Add(outa);
            if(ds.Count>50)
            {
                ds.RemoveAt(0);
            }
            access.SetTwig(0, ds.ToArray());
            //Thread.Sleep(10);
           
           // Document?.Solution.ReleaseExpirationBlock();
            //Document?.Solution.DelayedExpire(this);
        }
      
       
        public class AudioMonitor
        {
            private WaveInEvent waveIn;
            private float currentRMS;

            public void Start()
            {
                waveIn = new WaveInEvent
                {
                    WaveFormat = new WaveFormat(44100, 1) // 单声道 44.1kHz
                };

                waveIn.DataAvailable += OnDataAvailable;
                waveIn.StartRecording();
            }

            private void OnDataAvailable(object sender, WaveInEventArgs e)
            {
                int bytesPerSample = 2;
                int sampleCount = e.BytesRecorded / bytesPerSample;
                float sumSquares = 0f;

                for (int i = 0; i < e.BytesRecorded; i += bytesPerSample)
                {
                    short sample = BitConverter.ToInt16(e.Buffer, i);
                    float sample32 = sample / 32768f;
                    sumSquares += sample32 * sample32;
                }

                currentRMS = (float)Math.Sqrt(sumSquares / sampleCount);
            }

            public float GetRMS() => currentRMS;

            public void Stop()
            {
                waveIn?.StopRecording();
                waveIn?.Dispose();
            }
        }
    }
}
