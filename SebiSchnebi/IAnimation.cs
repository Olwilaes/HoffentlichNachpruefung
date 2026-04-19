using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SebiSchnebi
{
    public interface IAnimation
    {
        public void WaitForThread();


        void Start();
    }
}