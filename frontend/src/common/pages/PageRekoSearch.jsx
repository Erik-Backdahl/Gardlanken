import { useState, useEffect, useCallback } from "react";
import { useSearchParams } from "react-router-dom";
import styled, { keyframes } from "styled-components";
import { BASE_URL } from "../types/endpointUrl";

function formatDistance(meters) {
  if (meters < 1000) return `${Math.round(meters)} m`;
  return `${(meters / 1000).toFixed(1)} km`;
}

function formatPickup(isoString) {
  if (!isoString) return null;
  const date = new Date(isoString);
  return new Intl.DateTimeFormat("sv-SE", {
    weekday: "long",
    month: "short",
    day: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  }).format(date);
}
const spin = keyframes`
  to { transform: rotate(360deg); }
`;

const Page = styled.main`
  max-width: 900px;
  margin: 0 auto;
  padding: 2rem 1.25rem 4rem;
  font-family: var(--font-text);
`;
const Hero = styled.section`
  text-align: center;
  margin-bottom: 2.5rem;
`;

const HeroTitle = styled.h1`
  font-size: 2rem;
  font-weight: 700;
  margin: 0 0 0.5rem;

  color: var(--color-text);
  letter-spacing: -0.02em;
`;

const HeroSubtitle = styled.p`
  font-size: var(--font-size-m);
  color: #6b7280;
  margin: 0 0 1.5rem;
`;
const SearchForm = styled.form`
  display: flex;
  gap: var(--gap-s);
  max-width: 560px;

  margin: 0 auto;
`;
const SearchInputWrapper = styled.div`
  position: relative;
  flex: 1;
`;

const SearchIconWrapper = styled.svg` //dumb shit to center the magnifying glass
  position: absolute;
  left: 12px;
  top: 50%;
  transform: translateY(-50%);
  color: #9ca3af;
  pointer-events: none;
`;

const SearchInput = styled.input`
  width: 100%;
  height: 44px;
  padding-left: 40px;
  padding-right: 12px;
  border: 1.5px solid #e5e7eb;
  border-radius: 10px;
  font-size: 0.95rem;
  outline: none;
  box-sizing: border-box;
  transition: border-color 0.15s;

  &:focus {
    border-color: #1d9e75;
  }
`;

const SearchButton = styled.button`
  height: 44px;
  padding: 0 20px;
  background-color: #1d9e75;
  color: var(--color-white);
  border: none;
  border-radius: 10px;
  font-size: 0.95rem;
  font-weight: var(--font-weight-bold);
  cursor: pointer;
  white-space: nowrap;
  transition: background-color 0.15s;

  &:hover {
    background-color: #1a6b44;
  }
`;
const ResultsSection = styled.section`
  min-height: 120px;


`;

const ResultsCount = styled.p`
  font-size: var(--font-size-s);
  color: #6b7280;
  margin-bottom: 1.25rem;
`;

const Grid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(260px, 1fr));
  gap: 20px;
`;

const Card = styled.article`
  background: var(--color-white);
  border: 1px solid #e5e7eb;
  border-radius: 14px;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  transition: box-shadow 0.15s;

  &:hover {
    box-shadow: 0 4px 16px rgba(0, 0, 0, 0.08);
  }
`;

const CardImage = styled.div`
  height: 140px;
  background-image: url(${(props) => props.$src});
  background-size: cover;
  background-position: center;
  flex-shrink: 0;
`;

const CardImagePlaceholder = styled.div`
  height: 140px;
  background: linear-gradient(135deg, #e1f5ee 0%, #9fe1cb 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
`;

const PlaceholderIcon = styled.span`
  font-size: 40px;
  opacity: 0.6;
`;

const CardBody = styled.div`
  padding: 1rem 1.1rem 1.1rem;
  display: flex;
  flex-direction: column;
  gap: 6px;
  flex: 1;
`;

const CardHeader = styled.div`
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: var(--gap-s);
  margin-bottom: 2px;
`;

const CardTitle = styled.h2`
  font-size: var(--font-size-m);
  font-weight: var(--font-weight-bold);
  margin: 0;
  line-height: 1.3;
  color: var(--color-text);
  flex: 1;
`;

const DistanceBadge = styled.span`
  font-size: var(--font-size-xs);
  font-weight: var(--font-weight-bold);
  color: #0f6e56;
  background: #e1f5ee;
  border-radius: 20px;
  padding: 3px 9px;
  white-space: nowrap;
  flex-shrink: 0;
  margin-top: 2px;
`;

const CardMeta = styled.p`
  font-size: 0.82rem;
  color: #6b7280;
  margin: 0;
  display: flex;
  align-items: flex-start;
  gap: 5px;
  line-height: 1.4;

  svg {
    flex-shrink: 0;
    margin-top: 1px;
  }
`;

const CardLink = styled.a`
  display: block;
  margin-top: auto;
  text-align: center;
  background-color: #1d9e75;
  color: var(--color-white);
  text-decoration: none;
  border-radius: var(--border-radius-menu);

  font-size: var(--font-size-s);
  font-weight: var(--font-weight-bold);
  padding: 8px 0;
  transition: background-color 0.15s;

  &:hover {
    background-color: #1a6b44;
  }
`;
const StatusBox = styled.div`
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 3rem 1rem;
  gap: 12px;
`;

const StatusText = styled.p`
  color: ${(props) => (props.$error ? "var(--color-red)" : "#6b7280")};
  font-size: 0.95rem;
  margin: 0;
  text-align: center;
  max-width: 400px;
`;

const Spinner = styled.span`
  display: block;
  width: 28px;
  height: 28px;
  border: 3px solid #e5e7eb;
  border-top-color: #1d9e75;
  border-radius: 50%;
  animation: ${spin} 0.75s linear infinite;
`;

function RekoCard({ ring }) {
  const pickup = formatPickup(ring.nextPickup);

  return (
    <Card>
      {ring.pathToBackgroundPicture ? (
        <CardImage $src={ring.pathToBackgroundPicture} />
      ) : (
        <CardImagePlaceholder>
          <PlaceholderIcon>🌿</PlaceholderIcon>
        </CardImagePlaceholder>
      )}

      <CardBody>
        <CardHeader>
          <CardTitle>{ring.name}</CardTitle>
          <DistanceBadge>{formatDistance(ring.distanceInMeters)}</DistanceBadge>
        </CardHeader>

        <CardMeta>
          <svg
            width="14"
            height="14"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
            aria-hidden="true"
          >
            <path d="M20 10c0 6-8 12-8 12S4 16 4 10a8 8 0 1 1 16 0Z" />
            <circle cx="12" cy="10" r="3" />
          </svg>
          {ring.address}
        </CardMeta>

        {pickup && (
          <CardMeta>
            <svg
              width="14"
              height="14"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="2"
              strokeLinecap="round"
              strokeLinejoin="round"
              aria-hidden="true"
            >
              <rect x="3" y="4" width="18" height="18" rx="2" ry="2" />
              <line x1="16" y1="2" x2="16" y2="6" />
              <line x1="8" y1="2" x2="8" y2="6" />
              <line x1="3" y1="10" x2="21" y2="10" />
            </svg>
            Nästa hämtning: {pickup}
          </CardMeta>
        )}

        <CardLink href={`/hitta/reko/${ring.guid}`}>Visa ring</CardLink>
      </CardBody>
    </Card>
  );
}

function SearchBar({ defaultValue, onSearch }) {
  const [value, setValue] = useState(defaultValue ?? "");

  useEffect(() => {
    setValue(defaultValue ?? "");
  }, [defaultValue]);

  const handleSubmit = (e) => {
    e.preventDefault();
    const trimmed = value.trim();
    if (trimmed) onSearch(trimmed);
  };

  return (
    <SearchForm onSubmit={handleSubmit} role="search">
      <SearchInputWrapper>
        <SearchIconWrapper
          width="18"
          height="18"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          strokeWidth="2"
          strokeLinecap="round"
          strokeLinejoin="round"
          aria-hidden="true"
        >
          <circle cx="11" cy="11" r="8" />
          <path d="m21 21-4.35-4.35" />
        </SearchIconWrapper>
        <SearchInput
          type="search"
          value={value}
          onChange={(e) => setValue(e.target.value)}
          placeholder="Ange stad eller adress..."
          aria-label="Sök adress"
        />
      </SearchInputWrapper>
      <SearchButton type="submit">Sök</SearchButton>
    </SearchForm>
  );
}

export default function PageRekoSearch() {
  const [searchParams, setSearchParams] = useSearchParams();
  const address = searchParams.get("address") ?? "";

  const [results, setResults] = useState([]);
  const [status, setStatus] = useState("idle"); // idle | loading | success | error

  const fetchRings = useCallback(async (query) => {
    setStatus("loading");
    try {
      const res = await fetch(
        `${BASE_URL}/find-nearby-reko?address=${encodeURIComponent(query)}`
      );
      if (!res.ok) throw new Error(`HTTP ${res.status}`);
      const data = await res.json();
      setResults(data);
      setStatus("success");
    } catch (err) {
      console.error("Failed to fetch reko rings:", err);
      setResults([]);
      setStatus("error");
    }
  }, []);

  useEffect(() => {
    if (address) fetchRings(address);
    else setStatus("idle");
  }, [address, fetchRings]);

  const handleSearch = (query) => {
    setSearchParams({ address: query });
  };

  return (
    <Page>
      <Hero>
        <HeroTitle>Hitta Reko-Ringar nära dig</HeroTitle>
        <HeroSubtitle>
          Sök på stad eller adress för att hitta lokala REKO-ringar nära dig.
        </HeroSubtitle>
        <SearchBar defaultValue={address} onSearch={handleSearch} />
      </Hero>

      <ResultsSection aria-live="polite" aria-atomic="false">
        {status === "loading" && (
          <StatusBox>
            <Spinner aria-hidden="true" />
            <StatusText>Söker efter REKO-ringar…</StatusText>
          </StatusBox>
        )}

        {status === "error" && (
          <StatusBox>
            <StatusText $error>
              Något gick fel. Kontrollera din anslutning och försök igen.
            </StatusText>
          </StatusBox>
        )}

        {status === "success" && results.length === 0 && (
          <StatusBox>
            <StatusText>
              Inga REKO-ringar hittades nära <strong>"{address}"</strong>.
              Försök med en annan stad eller adress.
            </StatusText>
          </StatusBox>
        )}

        {status === "success" && results.length > 0 && (
          <>
            <ResultsCount>
              {results.length} ring{results.length !== 1 ? "ar" : ""} nära{" "}
              <strong>{address}</strong>
            </ResultsCount>
            <Grid>
              {results.map((ring) => (
                <RekoCard key={ring.guid} ring={ring} />
              ))}
            </Grid>
          </>
        )}

        {status === "idle" && (
          <StatusBox>
            <StatusText>Skriv in en adress ovan för att söka.</StatusText>
          </StatusBox>
        )}
      </ResultsSection>
    </Page>
  );
}