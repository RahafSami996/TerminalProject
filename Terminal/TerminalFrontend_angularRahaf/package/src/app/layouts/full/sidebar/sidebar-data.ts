import { NavItem } from './nav-item/nav-item';

export const navItems: NavItem[] = [
  {
    navCap: 'Home',
  },
  {
    displayName: 'Dashboard',
    iconName: 'layout-grid-add',
    route: '/dashboard',
    bgcolor: 'primary',
  },
  {
    displayName: 'CRM_Terminal',
    iconName: 'layout',
    route: '/crm_terminal',
    bgcolor: 'success',
  },
  
   
  {
    displayName: 'Terminal',
    iconName: 'layout',
    route: '/terminal/1',
    bgcolor: 'success',
    
  },
  {
    navCap: 'Auth',
  },
  // {
  //   displayName: 'Login',
  //   iconName: 'login',
  //   bgcolor: 'secondary',
  //   route: '/authentication',
  //   children: [
  //     {
  //       displayName: 'Login',
  //       iconName: 'point',
  //       bgcolor: 'tranparent',
  //       route: '/authentication/login',
  //     },
  //     {
  //       displayName: 'Side Login',
  //       iconName: 'point',
  //       bgcolor: 'tranparent',
  //       external: true,
  //       chip: true,
  //       chipClass: 'bg-light-primary text-primary', 
  //       chipContent: 'PRO',
  //       route: 'https://spike-angular-pro-main.netlify.app/authentication/login',
  //     },
  //   ],
  // },
  {
    displayName: 'Register',
    iconName: 'user-plus',
    bgcolor: 'warning',
    route: '/authentication',
    children: [
      {
        displayName: 'Register',
        iconName: 'point',
        bgcolor: 'tranparent',
        route: '/authentication/register',
      },
      {
        displayName: 'Side Register',
        iconName: 'point',
        bgcolor: 'tranparent',
        external: true,
        chip: true,
        chipClass: 'bg-light-primary text-primary',
        chipContent: 'PRO',
        route: 'https://spike-angular-pro-main.netlify.app/authentication/side-register',
      },
    ],
  },

  {
    displayName: 'Save-File',
    iconName: 'layout',
    route: '/Save-file',
    bgcolor: 'success',
  },
  {
    displayName: 'Seri-Log',
    iconName: 'layout',
    route: '/Seri-log',
    bgcolor: 'success',
  },
  
];
