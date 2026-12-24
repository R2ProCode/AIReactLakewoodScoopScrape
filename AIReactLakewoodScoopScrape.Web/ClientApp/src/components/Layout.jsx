import { Link } from 'react-router-dom';
import Icon from './Icons';

export default function Layout({ children }) {
  return (
    <div className="site-shell">
      <header className="site-header">
        <div className="header-inner">
          <Link to="/" className="brand" aria-label="Scoop Reader home">
            <span className="brand-mark"><Icon name="paper" size={25}/></span>
            <span>Scoop Reader</span>
          </Link>
          <a className="source-link" href="https://thelakewoodscoop.com/" target="_blank" rel="noreferrer">
            Visit The Lakewood Scoop <Icon name="external" size={16}/>
          </a>
        </div>
      </header>
      <main className="main-content">{children}</main>
      <footer className="site-footer">
        <span>Scoop Reader</span>
        <span>Articles sourced from The Lakewood Scoop</span>
      </footer>
    </div>
  );
}
