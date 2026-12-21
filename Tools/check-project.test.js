const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { checkProject } = require('./check-project');

const root = path.resolve(__dirname, '..');
test('checked-in project passes', () => assert.deepEqual(checkProject(root).errors, []));

function copy(t) {
    const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'hat07-check-'));
    t.after(() => fs.rmSync(dir, { recursive: true, force: true }));
    for (const name of ['Assets', 'Packages', 'ProjectSettings', 'Tools']) {
        fs.cpSync(path.join(root, name), path.join(dir, name), { recursive: true });
    }
    return dir;
}

for (const [name, file, transform, expected] of [
    ['disabled build scene', 'ProjectSettings/EditorBuildSettings.asset', s => s.replace('enabled: 1', 'enabled: 0'), /Gece sahnesi/],
    ['stale build GUID', 'Assets/Gece.unity.meta', s => s.replace(/^guid: .+$/m, 'guid: ' + 'b'.repeat(32)), /Gece sahnesi/],
    ['broken script binding', 'Assets/Gece.unity', s => s.replace(/guid: [0-9a-f]{32}/g, 'guid: ' + 'c'.repeat(32)), /NightBus bileşeni/],
    ['broken package manifest', 'Packages/manifest.json', () => '{"dependencies":[]}', /dependencies/],
]) {
    test(name, t => {
        const dir = copy(t);
        const target = path.join(dir, file);
        fs.writeFileSync(target, transform(fs.readFileSync(target, 'utf8')));
        assert.match(checkProject(dir).errors.join('\n'), expected);
    });
}

test('CLI exits nonzero and identifies a missing scene', t => {
    const dir = copy(t);
    fs.unlinkSync(path.join(dir, 'Assets/Gece.unity'));
    const result = require('node:child_process').spawnSync(process.execPath,
        [path.join(dir, 'Tools/check-project.js')], { cwd: os.tmpdir(), encoding: 'utf8' });
    assert.equal(result.status, 1);
    assert.match(result.stderr, /Assets\/Gece\.unity:/);
});
