//var prm = Sys.WebForms.PageRequestManager.getInstance();
//prm.add_initializeRequest(InitializeRequest);
//prm.add_endRequest(EndRequest);
var postBackElement;

function ExtractGridRowNumberFromControlId(controlId) {
    var testControlId = 'grdTimeRecSystem_ctl02_txtInternalOrd';
    var hasCtlInfix = document.getElementById(testControlId) != null;

    var rowNumber = '-1';
    if (hasCtlInfix) {
        rowNumber = controlId.split('_')[1].replace('ctl', '');
    } else {
        rowNumber = controlId.split('_')[2];
    }
    return rowNumber;
}

function GetGridCellControlReference(gridId, controlId, rowNumber) {
    var testControlId = 'grdTimeRecSystem_ctl02_txtInternalOrd';
    var hasCtlInfix = document.getElementById(testControlId) != null;
    var resultId = '';

    if (hasCtlInfix) {
        resultId = gridId + '_ctl' + (rowNumber.length > 1 ? rowNumber : '0' + rowNumber) + '_' + controlId;
    } else {
        resultId = gridId + '_' + controlId + '_' + rowNumber;
    }

    var controlObject = document.getElementById(resultId);
    return controlObject;
}

function InitializeRequest(sender, args) {
    postBackElement = args.get_postBackElement();
    if (postBackElement.id == 'btnSearch')
        $get("progressDivWithGif").style.display = "block";
}

function EndRequest(sender, args) {
    $get("progressDivWithGif").style.display = 'none';
}

function ShowCalendar() {
    var cal = $find("CalendarMon");
    for (var i = 0; i < cal._daysBody.rows.length; i++) {
        var row = cal._daysBody.rows[i];
        for (var j = 0; j < row.cells.length; j++) {
            if (j != 0)
                row.cells[j].firstChild.className = "ajax__calendar_invalid";
        }
    }
}

function OnSelectionCheck(sender, args) {
    if (sender)
        sender = new Date(sender);
    else
        sender = new Date();

    if (sender.getDay() != 0) {
        sender = new Date(sender.getTime() + (1 - sender.getDay()) * 24 * 60 * 60 * 1000);
    }
    else {
        sender = new Date(sender.getTime() + -6 * 24 * 60 * 60 * 1000);
    }

    var CurrentDate = new Date()

    $("#FromDate").val($.datepicker.formatDate('dd-M-yy', sender));
    $("#txtActiveDate").val($.datepicker.formatDate('dd-M-yy', sender));
    $("#lblStartDate").text($.datepicker.formatDate('MM dd,yy', sender));

    $("#dateMon").text($.datepicker.formatDate('dd-M-yy', sender));    

    sender.setDate(sender.getDate() + 1);   
    $("#dateTue").text($.datepicker.formatDate('dd-M-yy', sender));
    if (sender > CurrentDate) {
        document.getElementById("divTue").style.pointerEvents = "none";
        document.getElementById("divTue").style.background = "#e9e4e4";
    }

    sender.setDate(sender.getDate() + 1);
    $("#dateWed").text($.datepicker.formatDate('dd-M-yy', sender));
    if (sender > CurrentDate) {
        document.getElementById("divWed").style.pointerEvents = "none";
        document.getElementById("divWed").style.background = "#e9e4e4";
    }

    sender.setDate(sender.getDate() + 1);
    $("#dateThu").text($.datepicker.formatDate('dd-M-yy', sender));
    if (sender > CurrentDate) {
        document.getElementById("divThu").style.pointerEvents = "none";
        document.getElementById("divThu").style.background = "#e9e4e4";
    }

    sender.setDate(sender.getDate() + 1);
    $("#dateFri").text($.datepicker.formatDate('dd-M-yy', sender));
    if (sender > CurrentDate) {      
        document.getElementById("divFri").style.pointerEvents = "none";
        document.getElementById("divFri").style.background = "#e9e4e4";
    }

   
    sender.setDate(sender.getDate() + 1);
    $("#dateSat").text($.datepicker.formatDate('dd-M-yy', sender));
    if (sender > CurrentDate) {      
        document.getElementById("divSat").style.pointerEvents = "none";
        document.getElementById("divSat").style.background = "#e9e4e4";
    }

  
    sender.setDate(sender.getDate() + 1);
    $("#dateSun").text($.datepicker.formatDate('dd-M-yy', sender)); 
    if (sender > CurrentDate) {       
        document.getElementById("divSun").style.pointerEvents = "none";
        document.getElementById("divSun").style.background = "#e9e4e4";
    }

    $("#lblEndDate").text($.datepicker.formatDate('MM dd,yy', sender));
    $("#EndDate").val($.datepicker.formatDate('dd-M-yy', sender));
    //GetTotalHrsData();
    GetAllData();  
}


function TotalCal() {    
    var valMon = $("#valMon").text();
    var valTue = $("#valTue").text();
    var valWed = $("#valWed").text();
    var valThu = $("#valThu").text();
    var valFri = $("#valFri").text();
    var valSat = $("#valSat").text();
    var valSun = $("#valSun").text();

    var total = 0;

    if (valMon) {
        total = parseFloat(valMon);
    }

    if (valTue) {
        total = total + parseFloat(valTue);
    }

    if (valWed) {
        total = total + parseFloat(valWed);
    }

    if (valThu) {
        total = total + parseFloat(valThu);
    }

    if (valFri) {
        total = total + parseFloat(valFri);
    }

    if (valSat) {
        total = total + parseFloat(valSat);
    }

    if (valSun) {
        total = total + parseFloat(valSun);
    }

    $("#valTotal").text(total);

}





function ShowSearchPopUp(row) {
    document.getElementById("hdOrder").value = ExtractGridRowNumberFromControlId(row.id);
    $find("SearchBHId").show();
    return false;
}

//Check total hours
function CheckHours(currObj, preObjec) {
    var rowsLength = document.getElementById("grdTimeRecSystem").rows.length;
    var hours = 0;
    for (var index = 2; index <= rowsLength; index++) {
        var element = GetGridCellControlReference('grdTimeRecSystem', currObj, index);
        if (element != null && element.value != null && element.value != "")
            hours = hours + parseFloat(element.value);
    }

    if (hours > 8.5) {
        alert("Hours exceeding 8.5 hours for the day.");
    }

    if (hours > 24) {
        alert("Hours exceeding for the day.");
        preObjec.value = "";
        preObjec.focus();
    }
}

function Clear(rowIndex) {
    //var row = rowIndex.id.split('_'); //to get row containing image
    //var rIdx = parseInt(row[1].replace("ctl", ""), 10);
    //var rowNo = parseInt(rIdx); // + 2;
    //var id = "grdTimeRecSystem_ctl";

    //if (rowNo < 10)
    //    id = "grdTimeRecSystem_ctl0";

    var rowNumber = ExtractGridRowNumberFromControlId(rowIndex.id);
    if (!GetGridCellControlReference('grdTimeRecSystem', 'txtMond', rowNumber).disabled) {
        GetGridCellControlReference('grdTimeRecSystem', 'txtInternalOrd', rowNumber).value = '';
        GetGridCellControlReference('grdTimeRecSystem', 'ddActivityType', rowNumber).value = '';
        GetGridCellControlReference('grdTimeRecSystem', 'txtDescription', rowNumber).value = '';
        GetGridCellControlReference('grdTimeRecSystem', 'txtMond', rowNumber).value = '';
        GetGridCellControlReference('grdTimeRecSystem', 'txtTue', rowNumber).value = '';
        GetGridCellControlReference('grdTimeRecSystem', 'txtWed', rowNumber).value = '';
        GetGridCellControlReference('grdTimeRecSystem', 'txtThu', rowNumber).value = '';
        GetGridCellControlReference('grdTimeRecSystem', 'txtFri', rowNumber).value = '';
        GetGridCellControlReference('grdTimeRecSystem', 'txtSatu', rowNumber).value = '';
        GetGridCellControlReference('grdTimeRecSystem', 'txtSund', rowNumber).value = '';
    }

    //if (!document.getElementById(id + rowNo + "_txtMond").disabled) {
    //    document.getElementById(id + rowNo + "_txtInternalOrd").value = "";
    //    document.getElementById(id + rowNo + "_ddActivityType").value = "";
    //    document.getElementById(id + rowNo + "_txtDescription").value = "";
    //    document.getElementById(id + rowNo + "_txtMond").value = "";
    //    document.getElementById(id + rowNo + "_txtTue").value = "";
    //    document.getElementById(id + rowNo + "_txtWed").value = "";
    //    document.getElementById(id + rowNo + "_txtThu").value = "";
    //    document.getElementById(id + rowNo + "_txtFri").value = "";
    //    document.getElementById(id + rowNo + "_txtSatu").value = "";
    //    document.getElementById(id + rowNo + "_txtSund").value = "";
    //}
}

function SubmitValidate() {
    var rowsLength = document.getElementById("grdTimeRecSystem").rows.length;
    var isValid = true;
    var isNoOrder = true;
    var Mon = 0;
    var Tue = 0;
    var Wed = 0;
    var Thu = 0;
    var Fri = 0;
    var Sat = 0;
    var Sun = 0;
    var items = "";

    for (var index = 2; index <= rowsLength; index++) {
        //var id = "grdTimeRecSystem_ctl";
        //if (index <= 9)
        //    id = "grdTimeRecSystem_ctl0";
        //var ordId = document.getElementById(id + index + "_txtInternalOrd").value.trim();
        //var actTp = document.getElementById(id + index + "_ddActivityType").value;

        var ordId = GetGridCellControlReference('grdTimeRecSystem', 'txtInternalOrd', index).value;
        var actTp = GetGridCellControlReference('grdTimeRecSystem', 'ddActivityType', index).value;

        if (ordId != "" && actTp != "") {
            isNoOrder = false;
            items += index + ",";
            //Check less hrs
            Mon += parseFloat((GetGridCellControlReference('grdTimeRecSystem', 'txtMond', index).value == "") ? "0" : GetGridCellControlReference('grdTimeRecSystem', 'txtMond', index).value, 10);
            Mon += parseFloat((GetGridCellControlReference('grdTimeRecSystem', 'txtTue', index).value == "") ? "0" : GetGridCellControlReference('grdTimeRecSystem', 'txtTue', index).value, 10);
            Mon += parseFloat((GetGridCellControlReference('grdTimeRecSystem', 'txtWed', index).value == "") ? "0" : GetGridCellControlReference('grdTimeRecSystem', 'txtWed', index).value, 10);
            Mon += parseFloat((GetGridCellControlReference('grdTimeRecSystem', 'txtThu', index).value == "") ? "0" : GetGridCellControlReference('grdTimeRecSystem', 'txtThu', index).value, 10);
            Mon += parseFloat((GetGridCellControlReference('grdTimeRecSystem', 'txtFri', index).value == "") ? "0" : GetGridCellControlReference('grdTimeRecSystem', 'txtFri', index).value, 10);
            Mon += parseFloat((GetGridCellControlReference('grdTimeRecSystem', 'txtSatu', index).value == "") ? "0" : GetGridCellControlReference('grdTimeRecSystem', 'txtSatu', index).value, 10);
            Mon += parseFloat((GetGridCellControlReference('grdTimeRecSystem', 'txtSund', index).value == "") ? "0" : GetGridCellControlReference('grdTimeRecSystem', 'txtSund', index).value, 10);


            //Mon += parseFloat((document.getElementById(id + index + "_txtMond").value == "") ? "0" : document.getElementById(id + index + "_txtMond").value, 10);
            //Tue += parseFloat((document.getElementById(id + index + "_txtTue").value == "") ? "0" : document.getElementById(id + index + "_txtTue").value, 10);
            //Wed += parseFloat((document.getElementById(id + index + "_txtWed").value == "") ? "0" : document.getElementById(id + index + "_txtWed").value, 10);
            //Thu += parseFloat((document.getElementById(id + index + "_txtThu").value == "") ? "0" : document.getElementById(id + index + "_txtThu").value, 10);
            //Fri += parseFloat((document.getElementById(id + index + "_txtFri").value == "") ? "0" : document.getElementById(id + index + "_txtFri").value, 10);
            //Sat += parseFloat((document.getElementById(id + index + "_txtSatu").value == "") ? "0" : document.getElementById(id + index + "_txtSatu").value, 10);
            //Sun += parseFloat((document.getElementById(id + index + "_txtSund").value == "") ? "0" : document.getElementById(id + index + "_txtSund").value, 10);

            for (var i = index + 1; i <= rowsLength; i++) {
                //var ids = "grdTimeRecSystem_ctl";
                //if (i <= 9)
                //    ids = "grdTimeRecSystem_ctl0";

                if (parseInt(GetGridCellControlReference('grdTimeRecSystem', 'txtInternalOrd', i), 10) == parseInt(ordId, 10)) {
                    //if (parseInt(document.getElementById(ids + i + "_txtInternalOrd").value, 10) == parseInt(ordId, 10)) {
                    isValid = false;
                    alert("Internal Order should be unique");
                    break;
                }
            }
        }
        else {
            if (ordId != "") {
                isValid = false;
                alert("Please select Activity Type.");
            }
        }
        if (!isValid)
            break;
    }

    if (isValid && !isNoOrder) {
        if ((Mon != 0 && Mon < 8.5) || (Tue != 0 && Tue < 8.5) || (Thu != 0 && Thu < 8.5) || (Wed != 0 && Wed < 8.5) || (Fri != 0 && Fri < 8.5) || (Sat != 0 && Sat < 8.5) || (Sun != 0 && Sun < 8.5)) {
            var arrs = items.split(',');
            isValid = confirm("Total working hours for various dates is less than 8 hours.Do you want to Submit?");
            if (!isValid) {
                if (Mon != 0 && Mon < 8.5)
                    changeBackColor(arrs.length - 1, 3, '#FFCC99');
                else
                    changeBackColor(arrs.length - 1, 3, '#f4f4f5');

                if (Tue != 0 && Tue < 8.5)
                    changeBackColor(arrs.length - 1, 4, '#FFCC99');
                else
                    changeBackColor(arrs.length - 1, 4, '#f4f4f5');

                if (Wed != 0 && Wed < 8.5)
                    changeBackColor(arrs.length - 1, 5, '#FFCC99');
                else
                    changeBackColor(arrs.length - 1, 5, '#f4f4f5');

                if (Thu != 0 && Thu < 8.5)
                    changeBackColor(arrs.length - 1, 6, '#FFCC99');
                else
                    changeBackColor(arrs.length - 1, 6, '#f4f4f5');

                if (Fri != 0 && Fri < 8.5)
                    changeBackColor(arrs.length - 1, 7, '#FFCC99');
                else
                    changeBackColor(arrs.length - 1, 7, '#f4f4f5');

                if (Sat != 0 && Sat < 8.5)
                    changeBackColor(arrs.length - 1, 8, '#FFCC99');
                else
                    changeBackColor(arrs.length - 1, 8, '#f4f4f5');

                if (Sun != 0 && Sun < 8.5)
                    changeBackColor(arrs.length - 1, 9, '#FFCC99');
                else
                    changeBackColor(arrs.length - 1, 9, '#f4f4f5');
            }
        }
    }

    return isValid;
}


function changeBackColor(count, cellNo, cellColor) {
    for (var i = 0; i < count; i++)
        document.getElementsByName("SrowTable").item(i).cells[cellNo].bgColor = cellColor;
}

function SetValues(currrow) {
    var hasCtl = currrow.id.indexOf('ctl') == -1;
    var rowNo = parseInt(ExtractGridRowNumberFromControlId(currrow.id), 10);
    var check = true;

    index = rowNo - 2;
    var ordId = document.getElementById("search_table").rows[index].cells[0].innerText;

    for (var s = 2; s <= document.getElementById("task_table").rows.length; s++) {
        var txtInternalOrderElement = GetGridCellControlReference('task_table', 'txtInternalOrd', s);
        if (txtInternalOrderElement != null && txtInternalOrderElement.value != null && txtInternalOrderElement.value == ordId) {
            document.getElementById("lblPop").innerText = "Internal Order already exists";
            $find("BHPOPBUGS").show();
            check = false;
        }
    }

    var txtInternalOrderElement = GetGridCellControlReference('task_table', 'txtInternalOrd', document.getElementById('hdOrder').value);
    var txtDescriptionElement = GetGridCellControlReference('task_table', 'txtDescription', document.getElementById('hdOrder').value);

    if (check) {
        txtInternalOrderElement.value = ordId;
        txtDescriptionElement.value = document.getElementById("search_table").rows[index].cells[3].innerText;
        $find("SearchBHId").hide();
    }
    return false;
}


function ShowSearchProgress() {
    $find("SEARCHBHID").show();
}

//Sample Add row
//function Adds() {
//    //Sample
//    var DropDownList
//    var txtBox
//    var NewtxtBox
//    var GridView
//    var NewDropDownList
//    var RowTable
//    var NewRowTable
//    DropDownList = document.getElementById("grdTimeRecSystem_ctl16_ddActivityType");
//    txtBox = document.getElementById("grdTimeRecSystem_ctl16_txtInternalOrd");
//    GridView = document.getElementById('grdTimeRecSystem');
//    RowTable = document.getElementById('SrowTable');
//    NewDropDownList = DropDownList.cloneNode(true);
//    NewtxtBox = txtBox.cloneNode(true);
//    NewRowTable = RowTable.cloneNode(true);
//    NewtxtBox.id = "grdTimeRecSystem_ctl17_txtInternalOrd";
//    NewtxtBox.name = "grdTimeRecSystem$ctl17$txtInternalOrd";
//    NewDropDownList.id = "grdTimeRecSystem_ctl17_ddActivityType";
//    NewDropDownList.name = "grdTimeRecSystem$ctl17$ddActivityType";
//    var newGridViewRow = GridView.insertRow(GridView.rows.length);
//    var cellLeft = newGridViewRow.insertCell(0);
//    NewRowTable.cells[0].appendChild(NewtxtBox);
//    NewRowTable.cells[1].appendChild(NewDropDownList);
//    NewRowTable.appendChild(RowTable);

//    cellLeft.appendChild(NewRowTable);
//    //  count++;

//    return false;

//}

function Adds() {
    //Sample
    var DropDownList
    var txtBox
    var NewtxtBox
    var GridView
    var NewDropDownList
    var RowTable
    var NewRowTable
    var sat
    var NewSat
    DropDownList = document.getElementById("ddActivityType");
    txtBox = document.getElementById("txtInternalOrd");
    GridView = document.getElementById('SrowTable6');
    sat = document.getElementById("txtMond");

    NewDropDownList = DropDownList.cloneNode(true);
    NewtxtBox = txtBox.cloneNode(true);
    NewSat = sat.cloneNode(true);
    NewtxtBox.id = "txtInternalOrd1";
    NewtxtBox.name = "txtInternalOrdName1";
    NewDropDownList.id = "ddActivityType1";
    NewDropDownList.name = "ddActivityTypeName1";

    NewSat.id = "NewSat1";
    NewSat.name = "NewSatName1";
    var newGridViewRow = GridView.insertRow(GridView.rows.length);
    var cell0 = newGridViewRow.insertCell(0);
    var cell1 = newGridViewRow.insertCell(1);
    var cell2 = newGridViewRow.insertCell(2);
    var cell3 = newGridViewRow.insertCell(3);
    var cell4 = newGridViewRow.insertCell(5);
    var cell6 = newGridViewRow.insertCell(6);
    var cell7 = newGridViewRow.insertCell(7);
    var cell8 = newGridViewRow.insertCell(8);

    cell0.appendChild(NewtxtBox);
    cell1.appendChild(NewDropDownList);
    cell2.appendChild(NewSat);

    return false;
}