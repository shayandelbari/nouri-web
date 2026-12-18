/*
  Shows a preview of the image picked in a file input, and refuses files over the API's 5 MB limit before upload.

      <img id="logo-preview" hidden />
      <input type="file" data-image-preview="logo-preview" />
*/
(() => {
    const MAX_BYTES = 5 * 1024 * 1024;

    for (const input of document.querySelectorAll("input[type=file][data-image-preview]")) {
        const preview = document.getElementById(input.dataset.imagePreview);

        input.addEventListener("change", () => {
            // Free the previous preview's memory
            if (preview.src) {
                URL.revokeObjectURL(preview.src);
                preview.removeAttribute("src");
            }

            if (input.files[0]?.size > MAX_BYTES) {
                input.value = "";
                toast.show({ message: "The image must be 5 MB or smaller.", variant: "error" });
            }

            const file = input.files[0];
            preview.hidden = !file;
            if (file) {
                preview.src = URL.createObjectURL(file); // a temporary local address; nothing is uploaded yet
            }
        });
    }
})();
