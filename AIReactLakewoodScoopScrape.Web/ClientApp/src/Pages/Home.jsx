import { useCallback, useEffect, useState } from 'react';
import Icon from '../components/Icons';
import './Home.css';

function ArticleImage({ article, eager = false }) {
  const [failed, setFailed] = useState(false);
  return article.imageUrl && !failed
    ? <img src={article.imageUrl} alt="" loading={eager ? 'eager' : 'lazy'}
        onError={() => setFailed(true)} />
    : <div className="image-placeholder" aria-hidden="true"><Icon name="image" size={32}/></div>;
}

function ArticleCard({ article, featured = false }) {
  return (
    <article className={featured ? 'article-card featured-card' : 'article-card'}>
      <a className="article-image" href={article.url} target="_blank" rel="noreferrer"
        aria-label={'Read ' + article.title}>
        <ArticleImage key={article.imageUrl} article={article} eager={featured}/>
      </a>
      <div className="article-body">
        {featured && <span className="eyebrow featured-label"><span className="label-dot"/> Featured story</span>}
        <h3><a href={article.url} target="_blank" rel="noreferrer">{article.title}</a></h3>
        {article.blurb && <p className="article-blurb">{article.blurb}</p>}
        <div className="article-meta">
          <span><Icon name="comments" size={17}/> {article.commentCount == null
            ? 'Comments unavailable' : article.commentCount.toLocaleString() + (article.commentCount === 1 ? ' comment' : ' comments')}</span>
        </div>
      </div>
    </article>
  );
}

export default function Home() {
  const [feed, setFeed] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [search, setSearch] = useState('');

  const load = useCallback(async (refresh = false, signal) => {
    setLoading(true);
    setError('');
    try {
      const response = await fetch('/api/scoop' + (refresh ? '?refresh=true' : ''), { signal });
      if (!response.ok) throw new Error('Feed unavailable');
      const data = await response.json();
      if (!Array.isArray(data.articles)) throw new Error('Invalid feed');
      setFeed(data);
    } catch (err) {
      if (err.name !== 'AbortError') setError('The feed could not be loaded. Please try again.');
    } finally {
      if (!signal?.aborted) setLoading(false);
    }
  }, []);

  useEffect(() => {
    const controller = new AbortController();
    load(false, controller.signal);
    return () => controller.abort();
  }, [load]);

  const query = search.trim().toLowerCase();
  const articles = (feed?.articles ?? []).filter(a =>
    (a.title + ' ' + (a.blurb ?? '')).toLowerCase().includes(query));
  const updated = feed?.fetchedAt ? new Date(feed.fetchedAt).toLocaleTimeString([], { hour: 'numeric', minute: '2-digit' }) : '';

  return (
    <>
      <section className="masthead">
        <div className="masthead-rule"><span>Community news</span><span>Lakewood, New Jersey</span></div>
        <h1>The Lakewood Scoop<span className="headline-period">.</span></h1>
        <p>Local stories, headlines and conversations from the community.</p>
      </section>

      <section className="feed-section" aria-labelledby="feed-title">
        <div className="feed-toolbar">
          <div>
            <span className="eyebrow section-kicker">The news desk</span>
            <h2 id="feed-title">Latest stories</h2>
          </div>
          <div className="toolbar-actions">
            <label className="search-field">
              <Icon name="search" size={19}/>
              <input type="search" placeholder="Search stories" value={search}
                onChange={e => setSearch(e.target.value)} aria-label="Search stories"/>
            </label>
            <button className="refresh-button" type="button" onClick={() => load(true)} disabled={loading}>
              <Icon name="refresh" size={18}/> {loading ? 'Loading' : 'Refresh'}
            </button>
          </div>
        </div>
        <div className="feed-status" aria-live="polite">
          {feed && <span>{articles.length} {articles.length === 1 ? 'story' : 'stories'} · Updated {updated}</span>}
        </div>
        {error && <div className="error-message" role="alert">
          <span>{error}</span>
          <button type="button" onClick={() => load(true)} disabled={loading}>Try again</button>
        </div>}
        {loading && !feed && <div className="state-panel" role="status"><span className="spinner"/> Loading stories…</div>}
        {feed && articles.length === 0 && <div className="state-panel">No stories match your search.</div>}
        {articles.length > 0 && <div className="article-grid">
          {articles.map((article, index) => <ArticleCard key={article.url} article={article} featured={index === 0}/>)}
        </div>}
      </section>
    </>
  );
}
