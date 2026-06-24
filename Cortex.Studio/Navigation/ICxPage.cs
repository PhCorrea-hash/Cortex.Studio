using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Navigation
{
    public interface ICxPage
    {
        string PageTitle { get; }
        string PageDescription { get; }
    }
}
