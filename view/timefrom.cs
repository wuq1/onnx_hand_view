using Grasshopper2.Components;
using Grasshopper2.Display;
using Grasshopper2.Doc;
using Grasshopper2.Interop;
using Grasshopper2.UI;
using GrasshopperIO;
using Rhino.Display;
using Rhino.Geometry;
using System;
using System.Threading;

namespace madetime
{
    [IoId("074198f8-c957-48d1-958f-f2e454ec8f12")]
    public sealed class timeComponent : Component
    {
        public timeComponent() : base(new Nomen(
            "timeComponent",
            "Description",
            "time",
            "Section"))
        {
           
        }

        public timeComponent(IReader reader) : base(reader) { }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void AddInputs(InputAdder inputs)
        {

        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void AddOutputs(OutputAdder outputs)
        {
           outputs.AddGeneric("Output", "time", "Output description");
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="access">The IDataAccess object can be used to retrieve data from input parameters and 
        /// to store data in output parameters.</param>
        int t=0;
        protected override void Process(IDataAccess access)
        {
            t++;
            Random ran = new Random();
            access.SetItem(0, t);
         //   Thread.Sleep(1);
           // Document?.Solution.StartWait();

            Document?.Solution.DelayedExpire(this);
            //Document?.Solution.StartWait();

        }
        public override void UpdateDisplay(SolutionData data, DisplayRules rules, CancellationToken token)
        {
            base.UpdateDisplay(data, rules, token);
            
            
            

        }


        public override void DisplayWires(DisplayPipeline pipeline, Guises guises, ref BoundingBox extents)
        {
            //Thread.Sleep(30);
            base.DisplayWires(pipeline, guises, ref extents);
           // pipeline.DrawLine(ldraw, System.Drawing.Color.Blue);

        }
    }
}
