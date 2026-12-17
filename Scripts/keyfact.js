$(document).ready(function () {
    $('.restrict-div').find('input, textarea, select').attr('readonly', 'readonly');
    $(".numberOnly").forceNumeric();

    $('.IsNumber').keypress(function (event) {
        return isNumber(event, this);
    });

    $('.IsNuberThreeDigit').keypress(function (events) {
        return IsNuberThreeDigit(event, this);
    });

    $('.IsNumberTwoDigit').keypress(function (events) {
        return IsNumberTwoDigit(event, this);
    });

    $("#Quarters").change(function () {
        var quarter= $(this).val();
        var fy= $("#FinacialYear").val();
        if (quarter !== "" && fy !== "") {
            $.ajax({
                type: "GET",
                url: "./home/GetKeyFact",
                dataType: "json",
                data: { FYear: fy, quarter: quarter },
                success: function (data) {
                    console.log(data);
                    $("#FactId").val(data.FactId);
                    $("#TotalMw").val(data.TotalMw);
                    $("#WTGNo").val(data.WTGNo);
                    $("#ContriesPresence").val(data.ContriesPresence);
                    $("#InstalledPresence").val(data.InstalledPresence);
                    $("#CsAsia").val(data.CsAsia);
                    $("#CsNorthAmerica").val(data.CsNorthAmerica);
                    $("#CsSouthAmerica").val(data.CsSouthAmerica);
                    $("#CsAustralia").val(data.CsAustralia);
                    $("#CsEurope").val(data.CsEurope);
                    $("#CsAfrica").val(data.CsAfrica);
                    $("#InstalledCapcacity").val(data.InstalledCapcacity);
                    $("#TotalTurbineInd").val(data.TotalTurbineInd);
                    $("#AverageTurbineSize").val(data.AverageTurbineSize);
                    $("#PSSmallWtg").val(data.PSSmallWtg);
                    $("#PSMegawatt").val(data.PSMegawatt);
                    $("#PSMainStream").val(data.PSMainStream);
                    $("#GlobalHeadCount").val(data.GlobalHeadCount);
                    $("#IndianEmployee").val(data.IndianEmployee);
                    $("#WindBussuness").val(data.WindBussuness);
                    $("#SEForge").val(data.SEForge);
                    $("#Overseas").val(data.Overseas);
                    $("#ExitManufactureFac").val(data.ExitManufactureFac);
                    $("#ResearchDevelope").val(data.ResearchDevelope);
                    $("#TotalMWSerivePortfolio").val(data.TotalMWSerivePortfolio);
                    $("#TurbineServicePortfolio").val(data.TurbineServicePortfolio);
                    $("#AvgMachineAvailable").val(data.AvgMachineAvailable);
                    $("#IndWTG").val(data.IndWTG);
                    $("#IndMW").val(data.IndMW);
                    $("#SLWTG").val(data.SLWTG);
                    $("#SLMW").val(data.SLMW);
                    $("#AusWTG").val(data.AusWTG);
                    $("#AusMW").val(data.AusMW);
                    $("#SAWTG").val(data.SAWTG);
                    $("#SAMW").val(data.SAMW);
                    $("#PtgWTG").val(data.PtgWTG);
                    $("#ptgMW").val(data.ptgMW);
                    $("#RomWTG").val(data.RomWTG);
                    $("#RomMW").val(data.RomMW);
                    $("#SpainWTG").val(data.SpainWTG);
                    $("#SpainMW").val(data.SpainMW);
                    $("#TurkWTG").val(data.TurkWTG);
                    $("#TurkMW").val(data.TurkMW);
                    $("#NicaWTG").val(data.NicaWTG);
                    $("#NicarMW").val(data.NicarMW);
                    $("#OrderBookPosition").val(data.OrderBookPosition);
                    $("#ValOrderBook").val(data.ValOrderBook);
                    $("#CentralAuction").val(data.CentralAuction);
                    $("#StateAuction").val(data.StateAuction);
                    $("#CapativeOrRetail").val(data.CapativeOrRetail);
                    $("#CustomerGlob").val(data.CustomerGlob);
                    $("#EquivalentTo").val(data.EquivalentTo);
                    $("#EqvtToTree").val(data.EqvtToTree);
                    $("#EqvtToCars").val(data.EqvtToCars);
                    $("#EqvtToHousehold").val(data.EqvtToHousehold);
                    $("#EqvtToCoal").val(data.EqvtToCoal);
                    $("#EqvtToCo").val(data.EqvtToCo);
                }
            });
        }
    });
});