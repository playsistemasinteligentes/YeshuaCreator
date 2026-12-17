const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');

// Exercita validação e separação dos players sem alegar compatibilidade com TVs.
const elements = {};
function element(id) {
    return elements[id] ||= {
        value: '', textContent: '', children: [], handlers: {}, attrs: {},
        addEventListener(name, handler) { this.handlers[name] = handler; },
        appendChild(child) { this.children.push(child); },
        setAttribute(name, value) { this.attrs[name] = value; },
        removeAttribute(name) { delete this[name]; },
        load() {}, pause() { this.paused = true; }, play() { this.played = true; return Promise.resolve(); }
    };
}
const document = { getElementById: element, createElement: () => element('frame-' + Math.random()) };
const source = fs.readFileSync(path.resolve(__dirname, '../../../src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Front/wwwroot/tv-poc/player.js'), 'utf8');
vm.runInNewContext(source, { document, URL });
const submit = id => element(id).handlers.submit({ preventDefault() {} });

element('youtube-id').value = '../bad';
submit('youtube-form');
assert.match(element('youtube-message').textContent, /ID válido/);
assert.equal(element('youtube-player').children.length, 0);
element('youtube-id').value = 'abcdefghijk';
submit('youtube-form');
const frame = element('youtube-player').children[0];
assert.equal(frame.src, 'https://www.youtube.com/embed/abcdefghijk?autoplay=1&loop=1&playlist=abcdefghijk');
assert.match(frame.allow, /fullscreen/);

element('mp4-url').value = 'http://example.test/test.mp4';
submit('mp4-form');
assert.equal(element('mp4-player').src, undefined);
element('mp4-url').value = 'https://user:password@example.test/test.mp4';
submit('mp4-form');
assert.equal(element('mp4-player').src, undefined);
element('mp4-url').value = 'https://example.test/test.mp4?temporary=test';
submit('mp4-form');
assert.equal(element('mp4-player').src, 'https://example.test/test.mp4?temporary=test');
assert.equal(element('mp4-player').played, true);
assert.equal(frame.src.includes('example.test'), false);
element('mp4-player').handlers.error();
assert.match(element('mp4-message').textContent, /Não foi possível carregar/);
element('mp4-stop').handlers.click();
assert.equal(element('mp4-player').src, undefined);
assert.equal(element('mp4-player').paused, true);
console.log('tv-poc: validação dos players passou');
