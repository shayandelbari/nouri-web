/*
  Shows a preview of the image picked in a file input, and refuses files over the API's 5 MB limit before upload.
  If the img already has a src (the saved image), it comes back when the picked file is removed.

      <img id="logo-preview" hidden />
      <input type="file" data-image-preview="logo-preview" />
*/
(() => {
    const MAX_BYTES = 5 * 1024 * 1024;

    for (const input of document.querySelectorAll("input[type=file][data-image-preview]")) {
        const preview = document.getElementById(input.dataset.imagePreview);
        const savedSrc = preview.getAttribute("src");

        input.addEventListener("change", () => {
            URL.revokeObjectURL(preview.src); // frees the previous preview's memory; does nothing for a normal address

            if (input.files[0]?.size > MAX_BYTES) {
                input.value = "";
                toast.show({ message: "The image must be 5 MB or smaller.", variant: "error" });
            }

            const file = input.files[0];
            // createObjectURL gives a temporary local address; nothing is uploaded yet
            const src = file ? URL.createObjectURL(file) : savedSrc;
            preview.hidden = !src;
            if (src) {
                preview.src = src;
            } else {
                preview.removeAttribute("src");
            }
        });
    }
})();
