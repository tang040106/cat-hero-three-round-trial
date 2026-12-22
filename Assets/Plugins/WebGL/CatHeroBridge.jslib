mergeInto(LibraryManager.library, {
  CatHeroWebGLReady: function () {
    window.__CAT_HERO_READY__ = true;
    document.title = "CatHeroReady";
    console.log("CAT_HERO_READY");
  },
  CatHeroWebGLState: function (jsonPtr) {
    try {
      window.__CAT_HERO_STATE__ = UTF8ToString(jsonPtr);
    } catch (e) {
      window.__CAT_HERO_STATE__ = "";
    }
  }
});