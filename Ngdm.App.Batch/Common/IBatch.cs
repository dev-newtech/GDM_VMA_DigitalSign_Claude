using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Batch.Common
{
    interface IBatch
    {
        void Process(DateTime execDate);
    }
    interface IBatchAsync
    {
        Task ProcessAsync(DateTime execDate);
    }


}
