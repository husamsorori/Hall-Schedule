
function showFormDialog(controllerName, id = null) {
    let url = id ? `/${controllerName}/Edit/${id}` : `/${controllerName}/Create`; // تحديد الرابط بناءً على الحالة

    $.ajax({
        url: url,
        type: 'GET',
        success: function (result) {
            $('#editPartialContainer').html(result);
            $('#editModal').modal('show');
        }
    });
}
function submitForm(controllerName, id = null) {
    let form = $('#formModal');
    let url = id ? `/${controllerName}/Edit/${id}` : `/${controllerName}/Create`;

    $.ajax({
        url: url,
        type: 'POST',
        data: form.serialize(),
        success: function (response) {
            if (response.success) {
                // إعادة توجيه المستخدم إلى الـ Index
                window.location.href = `/${controllerName}/Index`; // تأكد من أن الـ URL صحيح
            } else {
                $('#editPartialContainer').html(response); // تحديث النافذة بالأخطاء بدلاً من الانتقال إلى صفحة أخرى
            }
        }
    });
}

