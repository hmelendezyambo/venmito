function blockUI(blockOverlay = true) {

    if (blockOverlay) {
        $("#blockUIOverlay").show();
    }
    $("#blockUIMessageHtml").show();
}

function unblockUI() {
    $("#blockUIOverlay").hide();
    $("#blockUIMessageHtml").hide();
}