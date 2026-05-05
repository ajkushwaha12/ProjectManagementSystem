// wait for DOM
$(document).ready(function () {

    let descIndex = $('#descContainer .form-raw').length;
    let pdfIndex = $('#pdfContainer .form-raw').length;
    // Add Description
    window.addDesc = function () {

        let html = `
        <div class="form-raw">
            <div class="form-txtfld">
                <input name="Descriptions[${descIndex}].Title" placeholder="Title">
            </div>
            <div class="form-txtfld txtfld50">
                <input name="Descriptions[${descIndex}].Heading" placeholder="heading">
            </div>
            <div class="form-txtfld txtfld50">
                <input name="Descriptions[${descIndex}].Description" placeholder="description">
            </div>
            <a href="javascript:void(0)" class="remove-row">
                <img src="/images/delete.gif"/>
            </a>
        </div>`;

        $("#descContainer").append(html);
        descIndex++;
    };


    // Add PDF
    window.addPdf = function () {

        let html = `
        <div class="form-raw">
            <div class="form-txtfld txtfld50">
                <input name="Pdfs[${pdfIndex}].Heading">
            </div>
            <div class="form-txtfld txtfld50">
                <input type="file" name="Pdfs[${pdfIndex}].File">
            </div>
            <a href="javascript:void(0)" class="remove-row">
                <img src="/images/delete.gif"/>
            </a>
        </div>`;

        $("#pdfContainer").append(html);
        pdfIndex++;
    };


    // Remove Row (event delegation — important)
    $(document).on("click", ".remove-row", function () {
        let parent = $(this).closest("#descContainer, #pdfContainer");

        $(this).closest(".form-raw").remove();

        if (parent.attr("id") === "descContainer") {
            reIndexDescriptions();
        } else {
            reIndexPdfs();
        }
    });             

    function reIndexDescriptions() {
        $('#descContainer .form-raw').each(function (i) {
            $(this).find('input').each(function () {
                let name = $(this).attr('name');

                if (name) {
                    name = name.replace(/Descriptions\[\d+\]/, `Descriptions[${i}]`);
                    $(this).attr('name', name);
                }
            });
        });

        // keep counter in sync
        descIndex = $('#descContainer .form-raw').length;
    }

    function reIndexPdfs() {
        $('#pdfContainer .form-raw').each(function (i) {
            $(this).find('input').each(function () {
                let name = $(this).attr('name');

                if (name) {
                    name = name.replace(/Pdfs\[\d+\]/, `Pdfs[${i}]`);
                    $(this).attr('name', name);
                }
            });
        });

        // keep counter in sync
        pdfIndex = $('#pdfContainer .form-raw').length;
    }



});