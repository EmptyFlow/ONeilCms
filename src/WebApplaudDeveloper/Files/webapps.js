function init() {
	const appIdentifier = '';

	const appApiInstance = {
		//Common
		getApiVersion: function () {
			return '1.0';
		},
		isSupportApi: function (api) {
			switch (api) {
				case 'share': return Promise.resolve(true);
				case 'keyvalue': return Promise.resolve(true);
				/*case 'webmail': return Promise.resolve(true);
				case 'room': return Promise.resolve(true);*/
				case 'filesystem': return Promise.resolve(true);
				default: return Promise.resolve(false);
			}
		},
		getMachineInfo: function (detail) {
			switch (api) {
				case 'cpu': return Promise.resolve('');
				case 'memory': return Promise.resolve('');
				case 'bitness': return Promise.resolve('');
				case 'os': return Promise.resolve('');
				default: return Promise.resolve('');
			}
		},
		isSupportFeatures: function (feature) {
			return Promise.resolve(false);
		},
		//Apps
		getApps: async function () {
			const response = await fetch('/apps');
			return await response.json();
		},
		openApp: async function (appId) {
			const response = await fetch('/openapp', { method: 'POST', body: JSON.stringify(appId), headers: { "Content-Type": "application/json" } });
			const redirectUrl = await response.text();
			if (redirectUrl) window.location = redirectUrl;
		},
		openDrawer: async function () {
			const response = await fetch('/opendrawer', { method: 'POST', body: JSON.stringify(appId), });
			const redirectUrl = await response.text();
			if (redirectUrl) window.location = redirectUrl;
		},
		closeApp: async function (appId) {
			const response = await fetch('/closeapp?appid=' + appId, { method: 'POST', body: JSON.stringify(appId || appIdentifier), headers: { "Content-Type": "application/json" } });
			return await response.json();
		},
		//FileSystem
		getFolderRoots: async function (appId) {
			const response = await fetch(`/folderroots?appid=${appId || appIdentifier}`);
			return await response.json();
		},
		getFolderItems: async function (rootId, id, appId) {
			const response = await fetch(`/folderitems?rootid=${rootId}&appid=${appId || appIdentifier}` + (!id ? '' : `&id=${id}`));
			return await response.json();
		},
		getParentFolder: async function (rootId, id, appId) {
			const response = await fetch(`/getparentfolder?rootid=${rootId}&appid=${appId || appIdentifier}&id=${id}`);
			return await response.json();
		},
		getFileUrl: function (rootId, id, appId) {
			return Promise.resolve(`/file?rootid=${rootId}&id=${id}&appid=${appId || appIdentifier}`);
		},
		setTextFileContent: async function (rootid, id, content, appId) {
			const response = await fetch(`/settextcontext?rootid=${rootid}&id=${id}&appid=${appId || appIdentifier}`, {
				method: 'POST',
				headers: { "Content-Type": "application/json" },
				body: JSON.stringify(content)
			});
			return await response.json();
		},
		setBinaryFileContent: function (id, content) {
		},
		createFile: async function (rootId, id, name, appId) {
			const response = await fetch(`/createfile?rootid=${rootId}&appid=${appId || appIdentifier}` + (!id ? '' : `&id=${id}`), {
				method: 'POST',
				headers: { "Content-Type": "application/json" },
				body: JSON.stringify(name)
			});
			return await response.json();
		},
		//Share
		runShareData: async function (shareType, content, attachmentFiles) {
			const model = {
				shareType: shareType,
				content: content,
				attachments: attachmentFiles
			};

			try {
				const response = await fetch(`/runsharedata`, {
					method: 'POST',
					headers: { "Content-Type": "application/json" },
					body: JSON.stringify(model)
				});
				const result = await response.json();
				const isPath = result.startsWith('http://') || result.startsWith('https://');
				if (!isPath) return { complete: false, message: result };

				window.location.href = result;
			} catch(ex) {
				return { complete: false, message: 'common error' };
			}
		},
		getShareData: async function (id, appId) {
			const response = await fetch(`/getsharedata?id=${id}&appid=${appId || appIdentifier}`, { method: 'DELETE' });
			return await response.json();
		},
		//KeyValue Database
		setKeyValue: async function (key, value, appId) {
			const response = await fetch(`/setkeyvalue?key=${key}&appid=${appId || appIdentifier}`, {
				method: 'POST',
				headers: { "Content-Type": "application/json" },
				body: JSON.stringify(value)
			});
			return await response.json();
		},
		removeKeyValue: async function (key, appId) {
			const response = await fetch(`/removekeyvalue?key=${key}&appid=${appId || appIdentifier}`, {method: 'DELETE'});
			return await response.json();
		},
		getKeyValue: async function (key, appId) {
			const response = await fetch(`/getkeyvalue?key=${key}&appid=${appId || appIdentifier}`);
			return await response.json();
		}
	}

	window.webAppApi = appApiInstance;
}
init();