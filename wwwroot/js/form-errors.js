/*
  Shows a form's errors in a toast when it's submitted with mistakes. The invalid fields also get a red border,
  which jquery-validation adds itself.
  Loaded by _ValidationScriptsPartial. Errors found by the server look the same: see ModelErrorsAsToastsAttribute.cs.
*/
(() => {
    let current = null; // the toast from the last try, replaced instead of piling up

    // "invalid-form" is jquery-validation's own event: the form was submitted, and stopped because of errors.
    $("form").on("invalid-form", (event, validator) => {
        const messages = [...new Set(validator.errorList.map((error) => error.message))];

        if (current) toast.dismiss(current);
        current = toast.show({
            title: messages.length > 1 ? "Please fix these" : undefined,
            message: messages.join("\n"), // one per line
            variant: "error"
        });
    });
})();
