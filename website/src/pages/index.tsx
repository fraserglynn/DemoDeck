import type {ReactNode} from 'react';
import Link from '@docusaurus/Link';
import useBaseUrl from '@docusaurus/useBaseUrl';
import useDocusaurusContext from '@docusaurus/useDocusaurusContext';
import Layout from '@theme/Layout';
import Heading from '@theme/Heading';
import styles from './index.module.css';

// These are in docs/images/screenshots, and show the deck that DemoDeck starts with
const screenshots = [
  {file: 'examples.png', caption: 'Mix text, pictures, videos and web pages'},
  {file: 'editor.png', caption: 'Build screens by splitting them into sections'},
  {file: 'linking.png', caption: "Choose where each section goes when it's tapped"},
  {file: 'settings.png', caption: 'Manage your screens and choose your own colours'},
  {file: 'web-page.png', caption: 'Show web pages, limited to the sites you choose'},
  {file: 'getting-started.png', caption: 'Learn how it works from the built-in guide'},
];

function Hero(): ReactNode {
  const {siteConfig} = useDocusaurusContext();

  return (
    <header className={styles.hero}>
      <div className="container">
        <img className={styles.logo} src={useBaseUrl('/demodeck.svg')} alt="" width={128} height={128} />
        <Heading as="h1" className={styles.title}>
          {siteConfig.title}
        </Heading>
        <p className={styles.tagline}>{siteConfig.tagline}</p>
        <div className={styles.buttons}>
          <Link className="button button--primary button--lg" href={siteConfig.customFields?.downloadUrl as string}>
            Download for Windows
          </Link>
          <Link className="button button--secondary button--lg" to="/docs/getting-started">
            Read the guide
          </Link>
        </div>
        <img
          className={styles.mainScreenshot}
          src={useBaseUrl('/screenshots/home.png')}
          alt="The home screen of DemoDeck's built-in guide"
        />
      </div>
    </header>
  );
}

function Screenshots(): ReactNode {
  const screenshotsUrl = useBaseUrl('/screenshots');

  return (
    <section className="container margin-vert--xl">
      <div className={styles.screenshots}>
        {screenshots.map((screenshot) => (
          <figure key={screenshot.file} className={styles.screenshot}>
            <img src={`${screenshotsUrl}/${screenshot.file}`} alt={screenshot.caption} loading="lazy" />
            <figcaption>{screenshot.caption}</figcaption>
          </figure>
        ))}
      </div>
    </section>
  );
}

export default function Home(): ReactNode {
  const {siteConfig} = useDocusaurusContext();

  return (
    <Layout description={siteConfig.tagline}>
      <Hero />
      <main>
        <Screenshots />
      </main>
    </Layout>
  );
}
