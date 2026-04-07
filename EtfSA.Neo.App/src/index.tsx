import 'reflect-metadata';
import * as React from 'react';
import ReactDOM from 'react-dom/client';
import './AppSetup';
import App from './App';
import { AppService, Types } from './Services/AppService';

(async function init() {

    let renderComponent = <App />;

    try {
        await AppService.get(Types.Neo.Config.ConfigService).loadConfig();

        const authService = AppService.get(Types.Services.AppAuthenticationService);
        await authService.loadUserFromSession();

    } catch (e) {
        console.log(e);
        renderComponent = <div>The app failed to load.</div>;
    }

    // React init
    const root = ReactDOM.createRoot(document.getElementById('root') as HTMLElement);
    root.render(renderComponent);
    
})();

// Uncomment the following section if you want to enable offline support or want index.html served from cache.
// This will make your app startup time immediate, since no requests need to be made to the server.
// If a new index.html file exists on the server, the user will be shown a message (after a few seconds from the app loading) saying a new version is available, click ok to update.
// Move to imports section: import registerServiceWorker from './registerServiceWorker';
// registerServiceWorker();