using System.Text.Json;

namespace DemoDeck.Helpers
{
    // The browser can allow a camera or microphone but not choose which one, so this makes pages ask for the chosen one.
    public static class WebDeviceHelper
    {
        private const string Script = """
            (() => {
                if (!window.MediaDevices) {
                    return;
                }

                const chosen = CHOSEN;
                const original = MediaDevices.prototype.getUserMedia;

                // The browser adds the hardware id to some names.
                const isChosen = (kind, label) => label === chosen[kind] || label.replace(/ \((?:[0-9a-f]{4}:[0-9a-f]{4}|Bluetooth)\)$/i, '') === chosen[kind];

                const askFor = (constraints, kinds, ids) => {
                    const result = { ...constraints };
                    for (const kind of kinds) {
                        const { deviceId, groupId, ...others } = constraints[kind] === true ? {} : constraints[kind];
                        result[kind] = ids ? { ...others, deviceId: { exact: ids[kind] } } : others;
                    }
                    return result;
                };

                const findIds = async kinds => {
                    const devices = await navigator.mediaDevices.enumerateDevices();
                    const ids = {};
                    for (const kind of kinds) {
                        ids[kind] = devices.find(d => d.kind === `${kind}input` && isChosen(kind, d.label))?.deviceId;
                    }
                    return kinds.every(kind => ids[kind]) ? ids : null;
                };

                MediaDevices.prototype.getUserMedia = async function (constraints) {
                    const kinds = ['video', 'audio'].filter(kind => constraints?.[kind] && chosen[kind]);
                    if (kinds.length === 0) {
                        return original.call(this, constraints);
                    }

                    let ids = await findIds(kinds);
                    if (!ids) {
                        // Names are hidden until the page has been allowed to use something, so the first try may open the wrong one.
                        try {
                            const stream = await original.call(this, askFor(constraints, kinds));
                            if (stream.getTracks().every(track => isChosen(track.kind, track.label))) {
                                return stream;
                            }
                            stream.getTracks().forEach(track => track.stop());
                        } catch (error) {
                            if (error.name === 'NotAllowedError') {
                                throw error;
                            }
                        }
                        ids = await findIds(kinds);
                    }

                    if (!ids) {
                        throw new DOMException('Requested device not found', 'NotFoundError');
                    }
                    return original.call(this, askFor(constraints, kinds, ids));
                };

                Navigator.prototype.getUserMedia = Navigator.prototype.webkitGetUserMedia = function (constraints, onSuccess, onError) {
                    navigator.mediaDevices.getUserMedia(constraints).then(onSuccess, onError);
                };
            })();
            """;

        public static string CreateScript(string camera, string microphone)
        {
            return Script.Replace("CHOSEN", JsonSerializer.Serialize(new { video = camera, audio = microphone }));
        }
    }
}
