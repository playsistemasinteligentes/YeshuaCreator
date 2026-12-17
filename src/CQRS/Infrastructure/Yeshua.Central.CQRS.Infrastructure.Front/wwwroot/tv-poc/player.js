(function () {
  'use strict';
  var byId = function (id) { return document.getElementById(id); };
  var video = byId('mp4-player');
  var mp4Message = byId('mp4-message');
  var youtubeMessage = byId('youtube-message');

  byId('youtube-form').addEventListener('submit', function (event) {
    event.preventDefault();
    var id = byId('youtube-id').value.trim();
    if (!/^[A-Za-z0-9_-]{11}$/.test(id)) {
      youtubeMessage.textContent = 'Informe um ID válido de 11 caracteres.';
      return;
    }
    var container = byId('youtube-player');
    container.textContent = '';
    var frame = document.createElement('iframe');
    frame.className = 'player';
    frame.title = 'Player incorporado do YouTube';
    frame.allow = 'autoplay; encrypted-media; fullscreen; picture-in-picture';
    frame.setAttribute('allowfullscreen', '');
    frame.src = 'https://www.youtube.com/embed/' + id + '?autoplay=1&loop=1&playlist=' + id;
    container.appendChild(frame);
    youtubeMessage.textContent = 'Player aberto. Use os controles do vídeo caso a reprodução automática seja bloqueada.';
  });
  byId('youtube-stop').addEventListener('click', function () {
    byId('youtube-player').textContent = '';
    youtubeMessage.textContent = 'Player fechado.';
  });

  byId('mp4-form').addEventListener('submit', function (event) {
    event.preventDefault();
    var url;
    try { url = new URL(byId('mp4-url').value.trim()); } catch (error) { url = null; }
    if (!url || url.protocol !== 'https:' || url.username || url.password) {
      mp4Message.textContent = 'Informe uma URL HTTPS válida, sem usuário ou senha.';
      return;
    }
    video.src = url.href;
    video.load();
    mp4Message.textContent = 'Carregando. Se necessário, use Reproduzir MP4.';
    var play = video.play();
    if (play && typeof play.catch === 'function') {
      play.catch(function () { mp4Message.textContent = 'A reprodução automática não começou. Use Reproduzir MP4.'; });
    }
  });
  byId('mp4-play').addEventListener('click', function () {
    var play = video.play();
    if (play && typeof play.catch === 'function') {
      play.catch(function () { mp4Message.textContent = 'Não foi possível reproduzir. Verifique a mídia e os controles da TV.'; });
    }
  });
  byId('mp4-fullscreen').addEventListener('click', function () {
    if (!video.requestFullscreen) {
      mp4Message.textContent = 'Tela cheia não disponível neste navegador. Tente os controles do player.';
      return;
    }
    var request = video.requestFullscreen();
    if (request && typeof request.catch === 'function') {
      request.catch(function () { mp4Message.textContent = 'Tela cheia não disponível. Tente os controles do player.'; });
    }
  });
  byId('mp4-stop').addEventListener('click', function () {
    video.pause();
    video.removeAttribute('src');
    video.load();
    mp4Message.textContent = 'Player fechado.';
  });
  video.addEventListener('playing', function () { mp4Message.textContent = 'Reproduzindo MP4.'; });
  video.addEventListener('error', function () { mp4Message.textContent = 'Não foi possível carregar o MP4. Verifique acesso, validade e formato da mídia.'; });
}());
