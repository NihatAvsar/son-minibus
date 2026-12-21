// Read-only checks for the Unity entry point in a fresh checkout.
const fs = require('node:fs');
const path = require('node:path');

function checkProject(root) {
    const errors = [];
    function read(file) {
        try {
            return fs.readFileSync(path.join(root, file), 'utf8').replace(/\r\n/g, '\n');
        } catch {
            errors.push(`${file}: dosya okunamadı.`);
            return '';
        }
    }
    function match(file, contents, pattern, reason) {
        const result = contents.match(pattern);
        if (contents && !result) errors.push(`${file}: ${reason}`);
        return result;
    }
    const versionFile = 'ProjectSettings/ProjectVersion.txt';
    const version = match(versionFile, read(versionFile),
        /^m_EditorVersion:\s*(\d+\.\d+\.\d+[a-z]\d+)[ \t]*$/m,
        'Unity sürümü bulunamadı.')?.[1];
    const manifest = 'Packages/manifest.json';
    const json = read(manifest);
    if (json) {
        try {
            const deps = JSON.parse(json)?.dependencies;
            if (!deps || typeof deps !== 'object' || Array.isArray(deps)) throw Error();
        } catch {
            errors.push(`${manifest}: geçerli bir dependencies nesnesi bulunamadı.`);
        }
    }

    const sceneFile = 'Assets/Gece.unity';
    const scene = read(sceneFile);
    const guidOf = file => match(file, read(file), /^guid: ([0-9a-f]{32})[ \t]*$/m,
        'Unity GUID değeri bulunamadı.')?.[1];
    const sceneGuid = guidOf(sceneFile + '.meta');
    const busFile = 'Assets/Scripts/NightBus.cs';
    match(busFile, read(busFile), /\bclass\s+NightBus\s*:\s*MonoBehaviour\b/,
        'NightBus bileşeni bulunamadı.');
    const busGuid = guidOf(busFile + '.meta');
    const scriptRefs = [...scene.matchAll(/^\s*m_Script: \{fileID: 11500000, guid: ([0-9a-f]{32}), type: 3\}\s*$/gm)];
    if (scene && busGuid && !scriptRefs.some(ref => ref[1] === busGuid)) {
        errors.push(`${sceneFile}: NightBus bileşeni doğru GUID ile bağlı değil.`);
    }
    const settingsFile = 'ProjectSettings/EditorBuildSettings.asset';
    const settings = read(settingsFile);
    const entries = [...settings.matchAll(/^\s*- enabled: ([01])\n[ \t]+path: (.+)\n[ \t]+guid: ([0-9a-f]{32})[ \t]*$/gm)];
    if (settings && sceneGuid && !entries.some(([, enabled, name, guid]) =>
        enabled === '1' && name === sceneFile && guid === sceneGuid)) {
        errors.push(`${settingsFile}: Gece sahnesi doğru GUID ile etkin değil.`);
    }
    return { errors, version };
}

if (require.main === module) {
    const { errors, version } = checkProject(path.resolve(__dirname, '..'));
    if (errors.length) {
        for (const error of errors) console.error(error);
        process.exitCode = 1;
    } else {
        console.log(`OK: Unity ${version}; Gece sahnesi ve NightBus bağlantısı hazır.`);
    }
}
module.exports = { checkProject };
