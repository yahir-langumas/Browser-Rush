mergeInto(LibraryManager.library, {
  SendScoreToSite: function (scorePtr) {
    const score = UTF8ToString(scorePtr);
    window.dispatchEvent(new CustomEvent("unity:score", {
      detail: { score: Number(score) }
    }));
  }
});