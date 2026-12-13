mergeInto(LibraryManager.library, {
    ClownReadKeys: function () {
        var controls = window["clownControls"];
        return controls ? controls["read"]() : 0;
    },

    ClownShowScreen: function (screen) {
        var controls = window["clownControls"];
        if (controls) controls["show"](UTF8ToString(screen));
    }
});
