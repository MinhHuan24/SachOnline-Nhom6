<script>
    CKEDITOR.replace('mota', {
        filebrowserBrowseUrl: '/Areas/Plugin/ckfinder/ckfinder.html',
    filebrowserImageBrowseUrl: '/Areas/Plugin/ckfinder/ckfinder.html?type=Images',
    filebrowserUploadUrl: '/Areas/Plugin/ckfinder/core/connector/aspx/connector.aspx?command=QuickUpload&type=Files',
    filebrowserImageUploadUrl: '/Areas/Plugin/ckfinder/core/connector/aspx/connector.aspx?command=QuickUpload&type=Images'
    });
    CKFinder.setupCKEditor(editor);

    // Kiểm tra nếu có file ảnh đã được chọn
    var fileInput = document.querySelector('input[name="fFileUpload"]');
    fileInput.addEventListener('change', function(event) {
        var file = event.target.files[0];
    if (file) {
            // Xử lý đường dẫn file
            var reader = new FileReader();
    reader.onload = function(e) {
                var imageUrl = e.target.result;
    // Chèn ảnh vào CKEditor
    CKEDITOR.instances.mota.insertHtml('<img src="' + imageUrl + '" alt="Ảnh bìa" />');
            };
    reader.readAsDataURL(file);
        }
    });
</script>
