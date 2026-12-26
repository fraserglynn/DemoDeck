import type {Config} from '@docusaurus/types';
import type * as Preset from '@docusaurus/preset-classic';
import {getLatestDownloadUrl} from './plugins/github-releases';

// This runs in Node.js at build time, so no browser APIs or JSX here

const repositoryUrl = 'https://github.com/FraserGlynn/DemoDeck';

export default async function createConfig(): Promise<Config> {
  // The zip has the version in its name, so there's no address that always downloads the latest one
  const downloadUrl = (await getLatestDownloadUrl()) ?? `${repositoryUrl}/releases/latest`;

  return {
    title: 'DemoDeck',
    tagline: 'A full screen app for demo touchscreens at trade shows. Build your own screens from text, pictures, videos and web pages, then let visitors tap their way around.',
    favicon: 'demodeck.ico',

    future: {
      v4: true,
    },

    // The site has its own custom domain, so it's served from the root rather than /DemoDeck/
    url: 'https://demodeck.fraserglynn.co.uk',
    baseUrl: '/',
    trailingSlash: false,

    organizationName: 'FraserGlynn',
    projectName: 'DemoDeck',

    onBrokenLinks: 'throw',

    // Images are shared with the README and the app rather than copied, so they're only kept in one place.
    // Files in each folder are served from the root of the site, e.g. docs/images/screenshots/home.png is /screenshots/home.png
    staticDirectories: ['static', '../docs/images', '../DemoDeck/Assets'],

    i18n: {
      defaultLocale: 'en-GB',
      locales: ['en-GB'],
    },

    customFields: {
      downloadUrl,
    },

    plugins: ['./plugins/github-releases.ts'],

    presets: [
      [
        'classic',
        {
          docs: {
            sidebarPath: './sidebars.ts',
          },
          blog: false,
          theme: {
            customCss: './src/css/custom.css',
          },
        } satisfies Preset.Options,
      ],
    ],

    themeConfig: {
      image: 'screenshots/home.png',
      colorMode: {
        respectPrefersColorScheme: true,
      },
      navbar: {
        title: 'DemoDeck',
        logo: {
          alt: '',
          src: 'demodeck.svg',
        },
        items: [
          {
            type: 'docSidebar',
            sidebarId: 'guideSidebar',
            position: 'left',
            label: 'Guide',
          },
          {to: '/releases', label: 'Releases', position: 'left'},
          {
            href: downloadUrl,
            label: 'Download',
            position: 'right',
            className: 'navbar-download',
          },
          {
            href: repositoryUrl,
            label: 'GitHub',
            position: 'right',
          },
        ],
      },
      footer: {
        links: [
          {
            title: 'DemoDeck',
            items: [
              {label: 'Guide', to: '/docs/getting-started'},
              {label: 'Releases', to: '/releases'},
            ],
          },
          {
            title: 'More',
            items: [
              {label: 'GitHub', href: repositoryUrl},
              {label: 'Report an issue', href: `${repositoryUrl}/issues`},
            ],
          },
        ],
        copyright: '<br />Made by <a href="https://fraserglynn.co.uk">Fraser Glynn</a>.<br />DemoDeck is released under the MIT License.',
      },
    } satisfies Preset.ThemeConfig,
  };
}
