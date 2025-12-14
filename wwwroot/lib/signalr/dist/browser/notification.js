

"use strict";
//var connection = new signalR.HubConnectionBuilder().withUrl("/NotificationHub").build();


var connection = new signalR.HubConnectionBuilder()
    .configureLogging(signalR.LogLevel.Debug)
    //.withUrl("https://audanepadapps.com/NotificationHub", {
    .withUrl("http://localhost:5000/NotificationHub", {
      //skipNegotiation: true,
      //transport: signalR.HttpTransportType.WebSockets
    })
    .build();



connection.on("sendToUser", (empmodel) => {
    var IdentityUserId = $("#IdentityUserId").val();  
    var SysAdminIndicator = $("#SysAdminIndicator").val();  
    var DivisionHeadIndicator = $("#DivisionHeadIndicator").val(); 
    var DirectorIndicator = $("#DirectorIndicator").val(); 
    var OCEOIndicator = $("#OCEOIndicator").val(); 
 

    var model_obj = jQuery.parseJSON(empmodel);
  


    if(model_obj.OCEOIndicator == OCEOIndicator)
    {
        document.getElementById("workplandeptmain").innerHTML = model_obj.ProgrammeCategoryMain;
        document.getElementById("wpprocesstotal").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
        document.getElementById("wpprocesstask").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
    }
    else if(model_obj.DirectorIndicator == DirectorIndicator)
    {
        document.getElementById("workplandeptmain").innerHTML = model_obj.ProgrammeCategoryMain;
        document.getElementById("wpprocesstotal").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
        document.getElementById("wpprocesstask").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
    }
    else if(model_obj.DivisionHeadIndicator == DivisionHeadIndicator)
    {
        document.getElementById("workplandeptmain").innerHTML = model_obj.ProgrammeCategoryMain;
        document.getElementById("wpprocesstotal").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
        document.getElementById("wpprocesstask").innerHTML = model_obj.WorkplanTasksforProgrammeDept;

    }


   





  // var notificationdiv=document.getElementById("procurementdeptmain");
  // notificationdiv.appendChild(procdeptMainIndicator)

});
connection.start().catch(function (err) {
    return console.error(err.toString());
});












/*connection.start().then(function () {

}).catch(function (err) {
    return console.error(err.toString());
});*/