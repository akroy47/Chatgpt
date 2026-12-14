const viewer = document.querySelector("dialog");
const movie = viewer.querySelector("video");
const still = viewer.querySelector("img");
const caption = viewer.querySelector("p");
for (const link of document.querySelectorAll("#watch,.poster,.grid a")) {
  link.addEventListener("click", event => {
    if (!viewer.showModal || event.metaKey || event.ctrlKey || event.shiftKey) return;
    event.preventDefault();
    const play = link.href.endsWith(".mp4");
    still.hidden = caption.hidden = play;
    movie.hidden = !play;
    if (!play) {
      still.src = link.href;
      still.alt = link.querySelector("img").alt;
      caption.textContent = link.textContent;
    }
    viewer.showModal();
    if (play) movie.play().catch(() => {});
  });
}
viewer.querySelector("button").onclick = () => viewer.close();
viewer.addEventListener("click", e => { if (e.target === viewer) viewer.close(); });
viewer.addEventListener("close", () => { movie.pause(); movie.currentTime = 0; });
