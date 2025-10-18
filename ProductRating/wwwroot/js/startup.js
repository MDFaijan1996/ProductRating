function showLoading() {
    $('#loader').show();
}

function hideLoading() {
    $('#loader').hide();
}

$(document).on('submit', 'form.ajaxSubmit', function (e) {
    e.preventDefault();
    if (!$(this).valid()) {
        return false;
    }
    var $this = this;
    SaveFormAjaxSubmit($this);
    return false;
});

function SaveFormAjaxSubmit($this) {
    var callBack = window[$($this).attr('data-callback')];
    var form = $($this)[0];
    $postURL = $($this).attr('action');
    var data = new FormData(form);
    showLoading();
    $.ajax({
        type: "POST",
        enctype: 'multipart/form-data',
        url: $postURL,
        data: data,
        processData: false,
        contentType: false,
        cache: false,
        timeout: 600000,
        success: function (response) {
            hideLoading();
            var stat = response.status;
            if (stat) {
                $(".DisplayMessage").html(response.msg).addClass("alert alert-info text-white");

                setTimeout(function () {
                    $(".DisplayMessage").removeClass("alert alert-info text-white");
                    $(".DisplayMessage").html("");
                }, 5000);

                if (typeof callBack == "function") {
                    callBack(response);
                }
            }
            else {
                $(".DisplayMessage").html(response.msg).addClass("alert alert-danger text-white");
                setTimeout(function () {
                    $(".DisplayMessage").removeClass("alert alert-danger text-white");
                    $(".DisplayMessage").html("");
                }, 5000);
                hideLoading();
            }
        }, error: function (err) {
            $(".DisplayMessage").html(response.msg).addClass("alert alert-danger text-white");
            setTimeout(function () {
                $(".DisplayMessage").removeClass("alert alert-danger text-white");
                $(".DisplayMessage").html("");
            }, 5000);
            hideLoading();
        }
    });
}

function ReloadPage(response) {
    showLoading();
    window.location.reload();
}

$(document).on('click', '.ajaxDeleteWithoutRemarks', function (e) {
    e.preventDefault();
    let $tUrl = $(this).attr('href');
    let $callback = $(this).data('callback');
    if ($tUrl == '') {
        $tUrl = $(this).data('url');
    }
    $('#ajaxDeleteWithoutRemarks form').attr('action', $tUrl);
    $('#ajaxDeleteWithoutRemarks form').attr('data-callback', $callback);
    $('#ajaxDeleteWithoutRemarks').modal('show');
});

$(document).on('click', '.FilterButton', function (e) {
    showLoading();
});

function getVal($amt) {
    var ret = 0;
    if (isNaN($amt) || $amt == 0) { return ret; }
    $amt = $amt.toString().replace(/,/g, '');
    return parseFloat($amt);
}

$('#signUpButton').click(function (e) {
    showLoading();
    e.preventDefault();

    var isValid = true;
    $('.error-message').hide();

    if ($('#OwnerName').val().trim() === '') {
        $('#OwnerNameError').show();
        isValid = false;
    }

    var contact = $('#Contact').val();
    if (!/^\d{10}$/.test(contact)) {
        $('#ContactError').show();
        isValid = false;
    }

    if ($('#Address').val().trim() === '') {
        $('#AddressError').show();
        isValid = false;
    }

    var email = $('#Email').val();
    if (!validateEmail(email)) {
        $('#EmailError').show();
        isValid = false;
    }

    var password = $('#Password').val();
    if (password.length < 8) {
        $('#PasswordError').show();
        isValid = false;
    }

    var confirmPassword = $('#ConfirmPassword').val();
    if (confirmPassword !== password) {
        $('#ConfirmPasswordError').show();
        isValid = false;
    }

    if (isValid) {
        $('#signUpForm').submit();
    }
    else {
        hideLoading();
    }
});

function validateEmail(email) {
    var regex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    return regex.test(email);
}

function ReApplyDataTable($selector) {
    $selector = $selector || '.dataTable';
    oTable = $($selector).dataTable({
        "aoColumnDefs": [{
            "aTargets": [0]
        }],
        "oLanguage": {
            "sLengthMenu": "Show _MENU_ Rows",
            "sSearch": "",
            "oPaginate": {
                "sPrevious": "",
                "sNext": ""
            }
        },
        /*"aaSorting": [[1, 'asc']],*/
        "iDisplayLength": 100,
        "lengthMenu": [[10, 25, 50, 100, 500, -1], [10, 25, 50, 100, 500, "All"]],
        "fixedHeader": true
    });
    $('.dataTables_wrapper .dataTables_filter input').addClass("form-control input-sm").attr("placeholder", "Search");
}

function applySelect($selector) {
    $('.selected_data').each(function (index, item) {
        //console.log($(this).val());
        $(this).prev().val($(this).val());
    });

    $selector = $selector || "select.search-select";
    $($selector).select2({
        placeholder: "Select ",
        allowClear: true
    });
}

function ReApplyMajorJSComponents() {
    $('.datepicker').attr('placeholder', 'yyyy-mm-dd');

    applySelect();

    $('.ajaxLoad').each(function (index, item) {
        if (!$(this).hasClass('loaded')) {
            $(this).addClass('loaded');
            $(this).load($(this).data('url'));
        }
    });
}

$(document).ready(function () {
    ReApplyMajorJSComponents();
    ReApplyDataTable();
});

$(document).on("keyup", ".SearchInput", function () {
    let searchValue = this.value.toLowerCase();
    let allTabs = document.querySelectorAll('.tab-pane');
    let foundInTab = null;
    let anyResult = false;

    allTabs.forEach(function (tab) {
        let items = tab.querySelectorAll('.card.menu-item');
        let hasVisible = false;

        items.forEach(function (item) {
            let searchTitle = item.querySelector('.card-title').innerText.toLowerCase();

            if (searchValue === "" || searchTitle.includes(searchValue)) {
                item.parentElement.style.display = "";
                hasVisible = true;
            } else {
                item.parentElement.style.display = "none";
            }
        });

        // Get related tab button
        let tabId = tab.getAttribute("id");
        let trigger = document.querySelector(`[href="#${tabId}"]`);

        if (hasVisible) {
            tab.style.display = "";
            trigger.parentElement.style.display = "";
            if (!foundInTab) foundInTab = tab;
            anyResult = true;
        } else {
            tab.style.display = "none";
            trigger.parentElement.style.display = "none";
        }
    });

    // Switch to first tab that has results
    if (foundInTab) {
        let tabId = foundInTab.getAttribute("id");
        let trigger = document.querySelector(`[href="#${tabId}"]`);
        if (trigger) {
            let tab = new bootstrap.Tab(trigger);
            tab.show();
        }
    }

    // Show/Hide "No items found" message
    document.getElementById("noResults").style.display = anyResult ? "none" : "block";
});

$(document).on("click", ".DisplayHideSection", function () {
    var target = $(this).data("target");
    var icon = $(this).find("i");

    if ($(target).hasClass("d-none")) {
        $(target).removeClass("d-none");
        icon.addClass("rotate-180");
    } else {
        $(target).addClass("d-none");
        icon.removeClass("rotate-180");
    }
});

$(document).on('click', '.ViewDetails', function () {
    var target_id = $(this).data('target');
    if (target_id.indexOf("#") == -1) {
        target_id = "#" + target_id;
    }
    $(target_id).html('<div class="loader"></div>');
    var url = $(this).data('url');
    $(target_id).load(url);
});

$(document).on("change", "#prd02has_size", function () {
    var prd02has_size = $(this).is(":checked");
    if (prd02has_size == true) {
        $(".EnableSizeDetails").removeClass("d-none");
        $(".ProductExtraDetails").addClass("d-none");
    }
    else {
        $(".EnableSizeDetails").addClass("d-none");
        $(".ProductExtraDetails").removeClass("d-none");
    }
});

$(document).on('click', '.DynamicDivAdd', function () {
    var data_template = "#" + $(this).data("template");
    var data_target = "#" + $(this).data("target");
    var $temp = $(data_template).html();
    var totalRow = $(data_target + ' .table').length;
    $temp = $temp.replace(/{i}/g, totalRow + 1);
    $temp = $temp.replace(/{p}/g, totalRow + 1);
    $temp = $temp.replace(/_randID/g, totalRow);
    $(data_target).append($temp);
});

$(document).on('click', '.DynamicDivRemove', function () {
    var data_target = $(this).data("target");
    if (data_target != null && data_target != undefined) {
        $("#" + data_target).remove(); // remove row
    }
});