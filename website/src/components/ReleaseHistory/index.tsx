import type {ReactNode} from 'react';
import Layout from '@theme/Layout';
import Heading from '@theme/Heading';
import type {Release} from '../../../plugins/github-releases';
import styles from './styles.module.css';

const allReleasesUrl = 'https://github.com/FraserGlynn/DemoDeck/releases';

type Props = {
  releases: Release[];
};

function ReleaseEntry({release}: {release: Release}): ReactNode {
  return (
    <article className={styles.release}>
      <header className={styles.header}>
        <Heading as="h2" id={release.tag} className={styles.name}>
          {release.name}
        </Heading>
        {release.prerelease && <span className="badge badge--warning">Pre-release</span>}
        <time className={styles.date}>{release.date}</time>
      </header>

      {release.notesHtml ? (
        // The notes are GitHub's own HTML rendering of the release notes, written by us
        <div className={styles.notes} dangerouslySetInnerHTML={{__html: release.notesHtml}} />
      ) : (
        <p className={styles.noNotes}>No release notes.</p>
      )}

      <div className={styles.downloads}>
        {release.download && (
          <a className="button button--primary button--sm" href={release.download.url}>
            Download <span className={styles.size}>({release.download.size})</span>
          </a>
        )}
        <a className="button button--secondary button--sm" href={release.url}>
          View on GitHub
        </a>
      </div>
    </article>
  );
}

export default function ReleaseHistory({releases}: Props): ReactNode {
  return (
    <Layout title="Releases" description="Every DemoDeck release, with its notes and download.">
      <main className="container margin-vert--xl">
        <Heading as="h1">Releases</Heading>

        {releases.length === 0 ? (
          <p>
            The release history couldn't be loaded. See the <a href={allReleasesUrl}>releases on GitHub</a>.
          </p>
        ) : (
          releases.map((release) => <ReleaseEntry key={release.tag} release={release} />)
        )}
      </main>
    </Layout>
  );
}
