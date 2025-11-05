(function() {
  var __sections__ = {};
  (function() {
    for(var i = 0, s = document.getElementById('sections-script').getAttribute('data-sections').split(','); i < s.length; i++)
      __sections__[s[i]] = true;
  })();
  (function() {
  if (!__sections__["ss-facebook-message"] && !window.DesignMode) return;
  try {
    
	jQuery(document).ready(function($) {
		$(document).on('click', '.ss-fb-ms-bottom', function() {
			$('.ss-fb-ms-inner').show();
			$(this).hide();
		})

		$(document).on('click', '.offline_heading', function() {
			$('.ss-fb-ms-inner').hide();
			$('.ss-fb-ms-bottom').show();
		})
	})

  } catch(e) { console.error(e); }
})();

})();
if (!window.Typekit) window.Typekit = {}; window.Typekit.config = { "a": "9098501", "c": [".tk-proxima-nova", "\"proxima-nova\",sans-serif"], "fi": [139, 140, 171, 172, 173, 175, 176, 5474, 25136], "fc": [{ "id": 139, "family": "proxima-nova", "src": "https://use.typekit.net/af/71f83c/00000000000000003b9b093b/27/{format}{?primer,subset_id,fvd,v}", "descriptors": { "weight": "700", "style": "normal", "primer": "7cdcb44be4a7db8877ffa5c0007b8dd865b3bbc383831fe2ea177f62257a9191" } }, { "id": 140, "family": "proxima-nova", "src": "https://use.typekit.net/af/86b539/00000000000000003b9b093a/27/{format}{?primer,subset_id,fvd,v}", "descriptors": { "weight": "700", "style": "italic", "primer": "7cdcb44be4a7db8877ffa5c0007b8dd865b3bbc383831fe2ea177f62257a9191" } }, { "id": 171, "family": "proxima-nova", "src": "https://use.typekit.net/af/ed0e78/00000000000000003b9b0931/27/{format}{?primer,subset_id,fvd,v}", "descriptors": { "weight": "100", "style": "normal", "primer": "7cdcb44be4a7db8877ffa5c0007b8dd865b3bbc383831fe2ea177f62257a9191" } }, { "id": 172, "family": "proxima-nova", "src": "https://use.typekit.net/af/942fe1/00000000000000003b9b0930/27/{format}{?primer,subset_id,fvd,v}", "descriptors": { "weight": "100", "style": "italic", "primer": "7cdcb44be4a7db8877ffa5c0007b8dd865b3bbc383831fe2ea177f62257a9191" } }, { "id": 173, "family": "proxima-nova", "src": "https://use.typekit.net/af/27776b/00000000000000003b9b0939/27/{format}{?primer,subset_id,fvd,v}", "descriptors": { "weight": "600", "style": "normal", "primer": "7cdcb44be4a7db8877ffa5c0007b8dd865b3bbc383831fe2ea177f62257a9191" } }, { "id": 175, "family": "proxima-nova", "src": "https://use.typekit.net/af/4838bd/00000000000000003b9b0934/27/{format}{?primer,subset_id,fvd,v}", "descriptors": { "weight": "400", "style": "normal", "primer": "7cdcb44be4a7db8877ffa5c0007b8dd865b3bbc383831fe2ea177f62257a9191" } }, { "id": 176, "family": "proxima-nova", "src": "https://use.typekit.net/af/6aec08/00000000000000003b9b0935/27/{format}{?primer,subset_id,fvd,v}", "descriptors": { "weight": "400", "style": "italic", "primer": "7cdcb44be4a7db8877ffa5c0007b8dd865b3bbc383831fe2ea177f62257a9191" } }, { "id": 5474, "family": "proxima-nova", "src": "https://use.typekit.net/af/437c3d/00000000000000003b9b0932/27/{format}{?primer,subset_id,fvd,v}", "descriptors": { "weight": "300", "style": "normal", "primer": "7cdcb44be4a7db8877ffa5c0007b8dd865b3bbc383831fe2ea177f62257a9191" } }, { "id": 25136, "family": "proxima-nova", "src": "https://use.typekit.net/af/3331e6/00000000000000003b9b0936/27/{format}{?primer,subset_id,fvd,v}", "descriptors": { "weight": "500", "style": "normal", "primer": "7cdcb44be4a7db8877ffa5c0007b8dd865b3bbc383831fe2ea177f62257a9191" } }], "fn": ["proxima-nova", ["i1", "i4", "i7", "n1", "n3", "n4", "n5", "n6", "n7"]], "hn": "use.typekit.net", "ht": "tk", "js": "1.19.2", "kt": "twi7eqn", "l": "typekit", "ps": 1, "ping": "https://p.typekit.net/p.gif{?s,k,ht,h,f,a,js,app,e,_}", "pm": true, "type": "configurable", "vft": false };