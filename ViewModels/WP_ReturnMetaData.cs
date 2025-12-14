using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using NodaTime;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel;


namespace AUDANEPAD_Integrated.ViewModels
{
    public class WP_ReturnMetaData
    {
        public string mainrtnmsg { get; set; }
        public string mainrtntype { get; set; }

        public List<WP_ReturnMetaMessages> returnMessages { get; set; }

        public List<string> rtnMessages { get; set; }

        
    }
}