# Gårdslänken: en plattform för REKO-ringar

Vi gör det enkelt att handla närproducerat!

REKO (“Rejäl konsumtion”) är ett befintligt koncept där lokala livsmedelsproducenter, som bönder, säljer direkt till kunder vid förutbestämda tidpunkter och platser. I dagsläget administreras de flesta av Sveriges REKO-ringar med Facebookgrupper. Vår produkt erbjuder en bättre lösning.

Med Gårdslänken kan producenter ansluta sig till REKO-ringar, annonsera sina varor och ta emot beställningar. Kunder kan hitta producenter och REKO-ringar nära dem, söka på varor och lägga beställningar.

## Länkar

 Frontend main-maaker.cc.k3s.chas-lab.dev 
 Backend API:api-main-maaker.cc.k3s.chas-lab.dev Grafana:grafana.cc.k3s.chas-lab.dev/d/maaker-doe25-group-11/maaker 

## Infrastruktur

Appen körs på Kubernetes (CC-klustret) Images byggs med Docker multi-stage builds och lagras i GitLab Container Registry.

## CI/CD

Pipeline definierad i `.gitlab-ci.yml`. Vid merge till main byggs Docker-images, pushas till registry och deployas automatiskt till Kubernetes.

## Observability

Prometheus skrapar backend var 15:e sekund via en ServiceMonitor. Grafana-dashboardet visar request rate per endpoint. Två larm är konfigurerade:

- **MaakerHighErrorRate** — varning om mer än 5% av requests returnerar 5xx under 5 minuter
- **MaakerNoTraffic** — info om ingen trafik inkommer under 15 minuter

Larm skickas till Mattermost-kanalen `k8s-alarms`.

## Projektstruktur

```
k8s/        Kubernetes-manifest (deployments, services, ingress, monitoring)
scripts/    Deploy-script
.gitlab-ci.yml  Pipeline
```

