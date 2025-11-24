import { Routes } from '@angular/router';
import { StarterComponent } from './starter/starter.component';
import { TerminalComponent } from './terminal/terminal';
import { CrmTerminal } from './crm-terminal/crm-terminal';
import { SaveFile } from './save-file/save-file';
import { SiriLog } from './siri-log/siri-log';

export const PagesRoutes: Routes = [
{
  path: 'dashboard',
  component: StarterComponent,
  data: {
    title: 'Starter Page',
    urls: [
      { title: 'Dashboard', url: '/dashboards/dashboard1' },
      { title: 'Starter Page' },
    ],
  },
},
{
  path: 'terminal/:page',
  component: TerminalComponent,
  data: {
    title: 'Terminal',
    urls: [{ title: 'Terminal' }],
  },
},

{
  path: 'crm_terminal',
  component: CrmTerminal,
  data: {
    title: 'CRMTerminal',
    urls: [{ title: 'CRMTerminal' }],
  },
},

{
  path: 'Save-file',
  component: SaveFile,
  data: {
    title: 'SaveFile',
    urls: [{ title: 'SaveFile' }],
  },
},
{
  path: 'Seri-log',
  component: SiriLog,
  data: {
    title: 'SeriLog',
    urls: [{ title: 'SeriLog' }],
  },
},

];