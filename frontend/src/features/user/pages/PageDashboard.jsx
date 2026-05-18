import { useEffect, useState } from "react";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { getUserProfileById } from "../services/userService";
import { DashboardProducer } from "../layouts/DashboardProducer";

export default function PageDashboard() {
  const { user } = useAuth();
  const [isLoading, setIsLoading] = useState(true);
  const [success, setSuccess] = useState(false);
  const [dashboard, setDashboard] = useState({
    displayName: "Placeholder",
    givenReviewsCount: 0,
    followingCount: 0,
    followersCount: 0,
    optionalUserParameters: {
      contactEmail: null,
      phoneNumber: null,
      address: null,
    },
    admin: null,
    producerProducts: null,
    memberIn: null,
  });

  useEffect(() => {
    console.debug(user.id);
    getUserProfileById(user.id).then((result) => {
      result
        ? (setDashboard({
            ...dashboard,
            displayName: result.displayName ?? "Placeholder",
            givenReviewsCount: result.givenReviewsCount ?? 0,
            followingCount: result.followingCount ?? 0,
            followersCount: result.followersCount ?? 0,
            optionalUserParameters: {
              contactEmail: result.contactEmail ?? null,
              phoneNumber: result.phoneNumber ?? null,
              address: result.address ?? null,
            },
            admin: result.admin ?? null,
            producerProducts: result.producerProducts ?? null,
            memberIn: result.memberIn ?? null,
          }),
          setSuccess(true),
          setIsLoading(false))
        : (setSuccess(false), setIsLoading(false));
    });
  }, []);

  return (
    <>
      <title>{`Dashboard`}</title>
      {isLoading && <h1>{`Loading...`}</h1>}
      {!isLoading && !success && <h1>{`404 Not Found`}</h1>}
      {!isLoading && success && <DashboardProducer data={dashboard} />}
    </>
  );
}
