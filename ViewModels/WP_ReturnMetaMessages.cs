using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using NodaTime;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel;


namespace AUDANEPAD_Integrated.ViewModels
{
    public class WP_ReturnMetaMessages
    {
        public string return_msg { get; set; }
        public string return_type{ get; set; }
        
    }
}